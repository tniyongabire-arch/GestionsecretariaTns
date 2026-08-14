using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestionsecretariaTns.Models;
using GestionsecretariaTns.Data;

namespace GestionsecretariaTns.Services
{
    public class NotificationService
    {
        public event Action? OnNotificationChanged;
        private List<DebtNotification> _notifications = new();
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        // Static HashSet iguma mu mutwe wa porogaramu ngo izasomwe zizwi
        private static readonly HashSet<string> _readNotificationKeys = new();

        public NotificationService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<DebtNotification>> GetActiveNotificationsAsync()
        {
            var list = new List<DebtNotification>();
            var today = DateTime.Today;

            // AKAYUNGURUZO: Gufata gusa Paiements zabaye mu minsi 3 ishize (Kugira ngo izakera zose zizimire!)
            var dateLimitePaiement = today.AddDays(-3);
            int idCounter = 1;

            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                // --- 1. AMADENI (DETTES ACTIVE SEULEMENT) ---
                // Yungurura amadeni agifite Reste > 0 (Kugira ngo ayishuwe kera yose avemo!)
                var activeDebts = await context.Set<Dette>()
                    .Include(d => d.Client)
                    .Where(d => d.ResteAPayer > 0)
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var debt in activeDebts)
                {
                    if (debt == null || debt.Client == null) continue;

                    string clientNom = debt.Client.Nom ?? "Client";
                    decimal reste = debt.ResteAPayer;
                    DateTime dateEmprunt = debt.DateDette;

                    // Key yihariye ishingiye ku ngano y'ideni n'itariki
                    string keyDetteExpiree = $"dette_expiree_{debt.Id}_{reste}";
                    string keyResteImportant = $"reste_important_{debt.Id}_{reste}";

                    // 1. Dette expirée (+30 jours)
                    if ((today - dateEmprunt.Date).TotalDays > 30)
                    {
                        list.Add(new DebtNotification
                        {
                            Id = idCounter++,
                            Title = "Dette expirée (+30 jours)",
                            Message = $"Le client {clientNom} a une dette active depuis {(int)(today - dateEmprunt.Date).TotalDays} jours.",
                            Type = NotificationType.DettePlus30Jours,
                            CreatedAt = dateEmprunt,
                            IsRead = _readNotificationKeys.Contains(keyDetteExpiree)
                        });
                    }

                    // 2. Reste Important (> 10k FBU)
                    if (reste > 10000)
                    {
                        list.Add(new DebtNotification
                        {
                            Id = idCounter++,
                            Title = "Reste Important (> 10k FBU)",
                            Message = $"Le client {clientNom} a un reste de {reste} FBU non payé.",
                            Type = NotificationType.ResteSuperieur10k,
                            CreatedAt = dateEmprunt,
                            IsRead = _readNotificationKeys.Contains(keyResteImportant)
                        });
                    }
                }

                // --- 2. AYISHUWE (PAIEMENT DETTE - IBYA VUBA GUSA) ---
                var recentPaiementsRaw = await context.Set<PaiementDette>()
                    .Include("Dette")
                    .Include("Dette.Client")
                    .AsNoTracking()
                    .ToListAsync();

                foreach (object pObj in recentPaiementsRaw)
                {
                    dynamic p = pObj;
                    if (p == null || p.Dette?.Client == null) continue;

                    string clientNom = p.Dette.Client.Nom ?? "Client";

                    DateTime datePaiement = today;
                    try { datePaiement = p.DatePaiement; } catch { try { datePaiement = p.Date; } catch { } }

                    // Hano tuyungurure mu buryo bw'ukuri: niba paiement yaraye kera (inyuma y'iminsi 3), reka kuyizana mu nshya!
                    if (datePaiement.Date < dateLimitePaiement.Date) continue;

                    decimal montantVerse = 0;
                    try { montantVerse = p.MontantVerse; }
                    catch { try { montantVerse = p.Montant; } catch { try { montantVerse = p.MontantPaye; } catch { } } }

                    string keyPaiement = $"paiement_{p.Id}_{montantVerse}";

                    list.Add(new DebtNotification
                    {
                        Id = idCounter++,
                        Title = "Paiement Reçu",
                        Message = $"Le client {clientNom} a effectué un paiement de {montantVerse} FBU.",
                        Type = NotificationType.PaiementRecu,
                        CreatedAt = datePaiement,
                        IsRead = _readNotificationKeys.Contains(keyPaiement)
                    });
                }
            }
            catch (Exception)
            {
                // Kurinda porogaramu
            }

            _notifications = list.OrderByDescending(n => n.CreatedAt).ToList();
            NotifyStateChanged();
            return _notifications;
        }

        public void MarkAllAsRead()
        {
            try
            {
                foreach (var notif in _notifications)
                {
                    notif.IsRead = true;

                    // Gukora Key ishingiye ku butumwa neza ngo itazabura
                    string uniqueKey = notif.Type == NotificationType.PaiementRecu
                        ? $"paiement_{notif.Id}_{notif.Message.GetHashCode()}"
                        : $"dette_{notif.Id}_{notif.Message.GetHashCode()}";

                    _readNotificationKeys.Add(uniqueKey);
                }
            }
            catch { }
            NotifyStateChanged();
        }

        public int GetUnreadCount() => _notifications.Count(n => !n.IsRead);
        private void NotifyStateChanged() => OnNotificationChanged?.Invoke();
    }
}