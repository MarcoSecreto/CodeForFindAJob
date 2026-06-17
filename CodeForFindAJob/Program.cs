using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JobFinderUniversalDashboard
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class Job
    {
        public string ID { get; set; }
        public string Title { get; set; }
        public string Budget { get; set; }
        public string Employer { get; set; }
        public string Worker { get; set; }
        public string Status { get; set; }
        public string Rating { get; set; }
    }

    internal class Program
    {
        static List<User> Users = new List<User>();
        static List<Job> Jobs = new List<Job>();
        static Queue<string> LiveNotifications = new Queue<string>();
        static Stack<string> TransactionHistory = new Stack<string>();

        static void Main(string[] args)
        {
            Console.Title = "Universal Job Dashboard";
            LoadData();

            while (true)
            {
                User currentUser = LoginPortal();
                if (currentUser == null) continue;

                RunUniversalDashboard(currentUser);
            }
        }

        // ==========================================
        // UNIVERSAL MENU (WITH NOTIFICATION OPTION)
        // ==========================================
        static void RunUniversalDashboard(User user)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===============================================================================");
                Console.WriteLine($"  DASHBOARD | USER: {user.Username.ToUpper()}");
                Console.WriteLine("===============================================================================");
                Console.ResetColor();

                // Simple passive header alert count that doesn't force open a menu
                int alertCount = LiveNotifications.Where(n => n.StartsWith(user.Username + "|")).Count();
                if (alertCount > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($" 🔔 [ALERT] You have ({alertCount}) unread message(s) in your Inbox!\n");
                    Console.ResetColor();
                }

                Console.WriteLine(" [1] Find a Job");
                Console.WriteLine(" [2] Post a Job");
                Console.WriteLine(" [3] Review Applicants & Completions");
                Console.WriteLine(" [4] Track My Ongoing Work");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" [5] Check Notifications Inbox (Approved/Finished/Declined)");
                Console.ResetColor();
                Console.WriteLine(" [6] View History Ledger");
                Console.WriteLine(" [0] Logout");
                Console.WriteLine("-------------------------------------------------------------------------------");

                int choice = ReadInt("Enter choice > ");

                switch (choice)
                {
                    case 1: BrowseJobsBoard(user); break;
                    case 2: PostJob(user); break;
                    case 3: ReviewAndVerifyTasks(user); break;
                    case 4: TrackWorkerContracts(user); break;
                    case 5: CheckAndDisplayNotifications(user.Username); break; // Accessible anytime!
                    case 6: ViewGlobalLedger(); break;
                    case 0: return;
                }
            }
        }

        // ==========================================
        // JOB FINDING & CREATION METHODS
        // ==========================================
        static void PostJob(User user)
        {
            Console.Clear();
            Console.WriteLine("=== POST A JOB ===");
            Console.Write("Job Title: ");
            string title = Console.ReadLine().Trim();
            Console.Write("Budget (PHP): ");
            string budget = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(budget))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[!] Fields cannot be empty.");
                Console.ResetColor();
                Pause();
                return;
            }

            string id = "JOB" + new Random().Next(100, 999);
            Jobs.Add(new Job
            {
                ID = id,
                Title = title,
                Budget = budget,
                Employer = user.Username,
                Worker = "None",
                Status = "AVAILABLE",
                Rating = "N/A"
            });

            SaveData();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCESS] Job {id} posted successfully!");
            Console.ResetColor();
            Pause();
        }

        static void BrowseJobsBoard(User user)
        {
            Console.Clear();
            Console.WriteLine("=== FIND A JOB ===");

            var available = Jobs.Where(j => j.Status == "AVAILABLE" && !j.Employer.Equals(user.Username, StringComparison.OrdinalIgnoreCase)).ToList();

            if (available.Count == 0)
            {
                Console.WriteLine("\nNo available jobs at the moment.");
                Pause();
                return;
            }

            foreach (var j in available)
            {
                Console.WriteLine($" -> [ID: {j.ID}] {j.Title} | Pay: PHP {j.Budget} | Employer: {j.Employer}");
            }

            Console.Write("\nEnter Job ID to apply/accept (or press Enter to cancel): ");
            string targetId = Console.ReadLine().Trim().ToUpper();
            var match = available.FirstOrDefault(j => j.ID == targetId);

            if (match != null)
            {
                match.Worker = user.Username;
                match.Status = "ONGOING";

                AddNotification(match.Employer, "APPROVED", $"Job Alert! '{user.Username}' accepted your job: '{match.Title}' (ID: {match.ID}).");
                SaveData();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[SUCCESS] Job accepted! Track your progress in option [4].");
                Console.ResetColor();
                Pause();
            }
        }

        static void ReviewAndVerifyTasks(User user)
        {
            Console.Clear();
            Console.WriteLine("=== REVIEW APPLICANTS & COMPLETIONS ===");

            var pending = Jobs.Where(j => j.Employer.Equals(user.Username, StringComparison.OrdinalIgnoreCase) && j.Status == "PENDING_VERIFICATION").ToList();

            if (pending.Count == 0)
            {
                Console.WriteLine("\nNo pending work submissions require your review.");
                Pause();
                return;
            }

            foreach (var j in pending)
            {
                Console.WriteLine($" -> [ID: {j.ID}] {j.Title} | Worker: {j.Worker} | Cost: PHP {j.Budget}");
            }

            Console.Write("\nEnter Job ID to evaluate: ");
            string targetId = Console.ReadLine().Trim().ToUpper();
            var match = pending.FirstOrDefault(j => j.ID == targetId);

            if (match != null)
            {
                Console.Clear();
                Console.WriteLine($"Evaluating Job: {match.ID} ({match.Title})");
                Console.WriteLine("-------------------------------------------------------------------------------");
                Console.WriteLine(" [1] Approve Completion & Release Payment");
                Console.WriteLine(" [2] Reject & Request Revision");
                int choice = ReadInt("Selection > ");

                if (choice == 1)
                {
                    match.Status = "COMPLETED";

                    Console.Write("\nRate worker performance (1 to 5 Stars): ");
                    int stars = ReadInt("");
                    if (stars < 1) stars = 1; if (stars > 5) stars = 5;
                    match.Rating = new string('★', stars);

                    string stackPayload = $"{match.ID}|{match.Title}|{match.Worker}|{match.Budget}|{match.Rating}";
                    TransactionHistory.Push(stackPayload);

                    AddNotification(match.Worker, "FINISHED", $"Payment Released! '{user.Username}' marked your work on '{match.Title}' as complete. Rating: {match.Rating}");
                    SaveData();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n[SUCCESS] Job finalized and paid.");
                    Console.ResetColor();
                }
                else if (choice == 2)
                {
                    match.Status = "ONGOING";
                    AddNotification(match.Worker, "DECLINED", $"[!] Work Rejected: '{user.Username}' requested edits for job '{match.Title}'.");
                    SaveData();
                    Console.WriteLine("\n[INFO] Sent back to worker for corrections.");
                }
                Pause();
            }
        }

        static void TrackWorkerContracts(User user)
        {
            Console.Clear();
            Console.WriteLine("=== TRACK MY ONGOING WORK ===");
            var ongoing = Jobs.Where(j => j.Worker.Equals(user.Username, StringComparison.OrdinalIgnoreCase) && j.Status == "ONGOING").ToList();

            if (ongoing.Count == 0)
            {
                Console.WriteLine("\nYou have no active jobs in progress.");
                Pause();
                return;
            }

            foreach (var j in ongoing)
            {
                Console.WriteLine($" -> [ID: {j.ID}] {j.Title} | Earnings: PHP {j.Budget} | Client: {j.Employer}");
            }

            Console.Write("\nEnter Job ID to submit for approval: ");
            string targetId = Console.ReadLine().Trim().ToUpper();
            var match = ongoing.FirstOrDefault(j => j.ID == targetId);

            if (match != null)
            {
                match.Status = "PENDING_VERIFICATION";
                AddNotification(match.Employer, "FINISHED", $"Review Required: '{user.Username}' completed '{match.Title}' (ID: {match.ID}).");
                SaveData();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[SUCCESS] Job submitted! Waiting for employer approval.");
                Console.ResetColor();
                Pause();
            }
        }

        // ==========================================
        // PERSISTENT NOTIFICATION INBOX ENGINE
        // ==========================================
        static void CheckAndDisplayNotifications(string username)
        {
            while (true)
            {
                var personalNotifications = LiveNotifications.Where(n => n.StartsWith(username + "|")).ToList();

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===============================================================================");
                Console.WriteLine($"               NOTIFICATIONS INBOX | TOTAL ALERTS: {personalNotifications.Count} ");
                Console.WriteLine("===============================================================================");
                Console.ResetColor();
                Console.WriteLine(" [1] View Folder: Approved Applied Jobs");
                Console.WriteLine(" [2] View Folder: Jobs Finished / Submission Reviews");
                Console.WriteLine(" [3] View Folder: Declined / Returned Job Tasks");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" [4] Clear ALL My Notifications");
                Console.ResetColor();
                Console.WriteLine(" [0] Return to Main Menu");
                Console.WriteLine("-------------------------------------------------------------------------------");

                int choice = ReadInt("Select action > ");
                if (choice == 0) return;

                if (choice == 4)
                {
                    // Clear only this user's notifications, retain others
                    var otherUsersNotifs = LiveNotifications.Where(n => !n.StartsWith(username + "|")).ToList();
                    LiveNotifications.Clear();
                    foreach (var n in otherUsersNotifs) LiveNotifications.Enqueue(n);

                    SaveData();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n[SUCCESS] Inbox completely cleared.");
                    Console.ResetColor();
                    Pause();
                    continue;
                }

                string targetedCategoryCode = "";
                if (choice == 1) targetedCategoryCode = "APPROVED";
                else if (choice == 2) targetedCategoryCode = "FINISHED";
                else if (choice == 3) targetedCategoryCode = "DECLINED";
                else continue;

                var selectedFolderAlerts = personalNotifications
                    .Where(n => n.Split('|')[1] == targetedCategoryCode)
                    .ToList();

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"=== FOLDER INBOX: {targetedCategoryCode} ===");
                Console.WriteLine("-------------------------------------------------------------------------------");

                if (selectedFolderAlerts.Count == 0)
                {
                    Console.WriteLine("No notifications in this folder.");
                }
                else
                {
                    foreach (var notif in selectedFolderAlerts)
                    {
                        Console.WriteLine($" * {notif.Split('|')[2]}");
                    }
                }
                Console.WriteLine("-------------------------------------------------------------------------------");
                Console.ResetColor();
                Pause();
            }
        }

        static void AddNotification(string target, string category, string message)
        {
            LiveNotifications.Enqueue($"{target}|{category}|{message}");
            SaveData();
        }

        // ==========================================
        // SYSTEM ENGINE UTILITIES
        // ==========================================
        static void ViewGlobalLedger()
        {
            Console.Clear();
            Console.WriteLine("=== HISTORY LEDGER ===");
            if (TransactionHistory.Count == 0)
            {
                Console.WriteLine("\nNo completed entries logged yet.");
            }
            else
            {
                foreach (var log in TransactionHistory)
                {
                    var p = log.Split('|');
                    Console.WriteLine($" -> ID: {p[0]} | Job: {p[1]} | Worker: {p[2]} | Paid: PHP {p[3]} | Rating: {p[4]}");
                }
            }
            Pause();
        }

        static User LoginPortal()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===============================================================================");
                Console.WriteLine("                            UNIVERSAL TASK PORTAL                              ");
                Console.WriteLine("===============================================================================");
                Console.ResetColor();
                Console.WriteLine("\n [1] Login");
                Console.WriteLine(" [2] Register New Account");
                int choice = ReadInt("Selection > ");

                if (choice == 1)
                {
                    Console.Write("Username: ");
                    string u = Console.ReadLine().Trim();
                    Console.Write("Password: ");
                    string p = Console.ReadLine().Trim();

                    User user = Users.FirstOrDefault(x => x.Username.Equals(u, StringComparison.OrdinalIgnoreCase) && x.Password == p);
                    if (user != null) return user;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[!] Invalid credentials.");
                    Console.ResetColor();
                    Pause();
                }
                else if (choice == 2)
                {
                    Console.Write("Choose Username: ");
                    string u = Console.ReadLine().Trim();
                    if (Users.Any(x => x.Username.Equals(u, StringComparison.OrdinalIgnoreCase)))
                    {
                        Console.WriteLine("[!] Username taken.");
                        Pause();
                        continue;
                    }
                    Console.Write("Choose Password: ");
                    string p = Console.ReadLine().Trim();

                    Users.Add(new User { Username = u, Password = p });
                    SaveData();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[SUCCESS] Account created! You can now log in.");
                    Console.ResetColor();
                    Pause();
                }
            }
        }

        static void SaveData()
        {
            File.WriteAllLines("users_universal.txt", Users.Select(u => $"{u.Username},{u.Password}"));
            File.WriteAllLines("jobs_universal.txt", Jobs.Select(j => $"{j.ID}|{j.Title}|{j.Budget}|{j.Employer}|{j.Worker}|{j.Status}|{j.Rating}"));
            File.WriteAllLines("notifications_universal.txt", LiveNotifications.ToList());
            File.WriteAllLines("history_universal.txt", TransactionHistory.ToArray());
        }

        static void LoadData()
        {
            if (File.Exists("users_universal.txt"))
            {
                Users = File.ReadAllLines("users_universal.txt")
                            .Select(l => l.Split(','))
                            .Where(p => p.Length == 2)
                            .Select(p => new User { Username = p[0], Password = p[1] }).ToList();
            }
            if (File.Exists("jobs_universal.txt"))
            {
                Jobs = File.ReadAllLines("jobs_universal.txt")
                           .Select(l => l.Split('|'))
                           .Where(p => p.Length == 7)
                           .Select(p => new Job { ID = p[0], Title = p[1], Budget = p[2], Employer = p[3], Worker = p[4], Status = p[5], Rating = p[6] }).ToList();
            }
            if (File.Exists("notifications_universal.txt"))
            {
                LiveNotifications.Clear();
                foreach (var line in File.ReadAllLines("notifications_universal.txt"))
                    if (!string.IsNullOrWhiteSpace(line)) LiveNotifications.Enqueue(line);
            }
            if (File.Exists("history_universal.txt"))
            {
                TransactionHistory.Clear();
                foreach (var line in File.ReadAllLines("history_universal.txt").Reverse())
                    if (!string.IsNullOrWhiteSpace(line)) TransactionHistory.Push(line);
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result)) return result;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[!] Numbers only.");
                Console.ResetColor();
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }
    }
}