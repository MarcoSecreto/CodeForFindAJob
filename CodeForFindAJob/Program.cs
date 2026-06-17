using System;
using System.Collections.Generic;
using System.IO;

namespace JobFinderUniversalDashboard
{
    internal class Program
    {
        // USERNAMES AND PASSWORDS ONLY
        static List<string> UserNames = new List<string>();
        static List<string> UserPasswords = new List<string>();

        // PARALLEL LISTS FOR JOBS (Replaces Public Class Job)
        static List<string> JobIDs = new List<string>();
        static List<string> JobTitles = new List<string>();
        static List<string> JobBudgets = new List<string>();
        static List<string> JobEmployers = new List<string>();
        static List<string> JobWorkers = new List<string>();
        static List<string> JobStatuses = new List<string>();
        static List<string> JobRatings = new List<string>();

        // Engine queues and stacks for simple text parsing
        static Queue<string> LiveNotifications = new Queue<string>();
        static Stack<string> TransactionHistory = new Stack<string>();

        static void Main(string[] args)
        {
            Console.Title = "Universal Job Dashboard";
            LoadData();

            while (true)
            {
                string currentUser = LoginPortal();
                if (currentUser == "") continue;

                RunUniversalDashboard(currentUser);
            }
        }

        // ==========================================
        // MAIN MENU LOOP (Loop-based Alert Counting)
        // ==========================================
        static void RunUniversalDashboard(string username)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===============================================================================");
                Console.WriteLine("  DASHBOARD | USER: " + username.ToUpper());
                Console.WriteLine("===============================================================================");
                Console.ResetColor();

                // Manual loop instead of LINQ count
                int alertCount = 0;
                foreach (string notif in LiveNotifications)
                {
                    string[] parts = notif.Split('|');
                    if (parts[0].Equals(username, StringComparison.OrdinalIgnoreCase))
                    {
                        alertCount++;
                    }
                }

                if (alertCount > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(" 🔔 [ALERT] You have (" + alertCount + ") unread message(s) in your Inbox!\n");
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
                    case 1: BrowseJobsBoard(username); break;
                    case 2: PostJob(username); break;
                    case 3: ReviewAndVerifyTasks(username); break;
                    case 4: TrackWorkerContracts(username); break;
                    case 5: CheckAndDisplayNotifications(username); break;
                    case 6: ViewGlobalLedger(); break;
                    case 0: return;
                }
            }
        }

        // ==========================================
        // CORE FEATURES (Using Loops & Synchronized Indexes)
        // ==========================================
        static void PostJob(string username)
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

            // Dynamically add data to parallel columns
            string newID = "JOB" + new Random().Next(100, 999);
            JobIDs.Add(newID);
            JobTitles.Add(title);
            JobBudgets.Add(budget);
            JobEmployers.Add(username);
            JobWorkers.Add("None");
            JobStatuses.Add("AVAILABLE");
            JobRatings.Add("N/A");

            SaveData();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[SUCCESS] Job " + newID + " posted successfully!");
            Console.ResetColor();
            Pause();
        }

        static void BrowseJobsBoard(string username)
        {
            Console.Clear();
            Console.WriteLine("=== FIND A JOB ===");

            int availableCount = 0;
            for (int i = 0; i < JobIDs.Count; i++)
            {
                if (JobStatuses[i] == "AVAILABLE" && !JobEmployers[i].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(" -> [ID: " + JobIDs[i] + "] " + JobTitles[i] + " | Pay: PHP " + JobBudgets[i] + " | Employer: " + JobEmployers[i]);
                    availableCount++;
                }
            }

            if (availableCount == 0)
            {
                Console.WriteLine("\nNo available jobs at the moment.");
                Pause();
                return;
            }

            Console.Write("\nEnter Job ID to apply/accept (or press Enter to cancel): ");
            string targetId = Console.ReadLine().Trim().ToUpper();
            if (targetId == "") return;

            // Search item placement manually
            int matchIndex = -1;
            for (int i = 0; i < JobIDs.Count; i++)
            {
                if (JobIDs[i] == targetId && JobStatuses[i] == "AVAILABLE" && !JobEmployers[i].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    matchIndex = i;
                    break;
                }
            }

            if (matchIndex != -1)
            {
                JobWorkers[matchIndex] = username;
                JobStatuses[matchIndex] = "ONGOING";

                AddNotification(JobEmployers[matchIndex], "APPROVED", "Job Alert! '" + username + "' accepted your job: '" + JobTitles[matchIndex] + "' (ID: " + JobIDs[matchIndex] + ").");
                SaveData();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[SUCCESS] Job accepted! Track your progress in option [4].");
                Console.ResetColor();
                Pause();
            }
        }

        static void ReviewAndVerifyTasks(string username)
        {
            Console.Clear();
            Console.WriteLine("=== REVIEW APPLICANTS & COMPLETIONS ===");

            int pendingCount = 0;
            for (int i = 0; i < JobIDs.Count; i++)
            {
                if (JobEmployers[i].Equals(username, StringComparison.OrdinalIgnoreCase) && JobStatuses[i] == "PENDING_VERIFICATION")
                {
                    Console.WriteLine(" -> [ID: " + JobIDs[i] + "] " + JobTitles[i] + " | Worker: " + JobWorkers[i] + " | Cost: PHP " + JobBudgets[i]);
                    pendingCount++;
                }
            }

            if (pendingCount == 0)
            {
                Console.WriteLine("\nNo pending work submissions require your review.");
                Pause();
                return;
            }

            Console.Write("\nEnter Job ID to evaluate: ");
            string targetId = Console.ReadLine().Trim().ToUpper();

            int matchIndex = -1;
            for (int i = 0; i < JobIDs.Count; i++)
            {
                if (JobIDs[i] == targetId && JobEmployers[i].Equals(username, StringComparison.OrdinalIgnoreCase) && JobStatuses[i] == "PENDING_VERIFICATION")
                {
                    matchIndex = i;
                    break;
                }
            }

            if (matchIndex != -1)
            {
                Console.Clear();
                Console.WriteLine("Evaluating Job: " + JobIDs[matchIndex] + " (" + JobTitles[matchIndex] + ")");
                Console.WriteLine("-------------------------------------------------------------------------------");
                Console.WriteLine(" [1] Approve Completion & Release Payment");
                Console.WriteLine(" [2] Reject & Request Revision");
                int choice = ReadInt("Selection > ");

                if (choice == 1)
                {
                    JobStatuses[matchIndex] = "COMPLETED";

                    Console.Write("\nRate worker performance (1 to 5 Stars): ");
                    int stars = ReadInt("");
                    if (stars < 1) stars = 1; if (stars > 5) stars = 5;
                    JobRatings[matchIndex] = new string('★', stars);

                    string stackPayload = JobIDs[matchIndex] + "|" + JobTitles[matchIndex] + "|" + JobWorkers[matchIndex] + "|" + JobBudgets[matchIndex] + "|" + JobRatings[matchIndex];
                    TransactionHistory.Push(stackPayload);

                    AddNotification(JobWorkers[matchIndex], "FINISHED", "Payment Released! '" + username + "' marked your work on '" + JobTitles[matchIndex] + "' as complete. Rating: " + JobRatings[matchIndex]);
                    SaveData();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n[SUCCESS] Job finalized and paid.");
                    Console.ResetColor();
                }
                else if (choice == 2)
                {
                    JobStatuses[matchIndex] = "ONGOING";
                    AddNotification(JobWorkers[matchIndex], "DECLINED", "[!] Work Rejected: '" + username + "' requested edits for job '" + JobTitles[matchIndex] + "'.");
                    SaveData();
                    Console.WriteLine("\n[INFO] Sent back to worker for corrections.");
                }
                Pause();
            }
        }

        static void TrackWorkerContracts(string username)
        {
            Console.Clear();
            Console.WriteLine("=== TRACK MY ONGOING WORK ===");

            int ongoingCount = 0;
            for (int i = 0; i < JobIDs.Count; i++)
            {
                if (JobWorkers[i].Equals(username, StringComparison.OrdinalIgnoreCase) && JobStatuses[i] == "ONGOING")
                {
                    Console.WriteLine(" -> [ID: " + JobIDs[i] + "] " + JobTitles[i] + " | Earnings: PHP " + JobBudgets[i] + " | Client: " + JobEmployers[i]);
                    ongoingCount++;
                }
            }

            if (ongoingCount == 0)
            {
                Console.WriteLine("\nYou have no active jobs in progress.");
                Pause();
                return;
            }

            Console.Write("\nEnter Job ID to submit for approval: ");
            string targetId = Console.ReadLine().Trim().ToUpper();

            int matchIndex = -1;
            for (int i = 0; i < JobIDs.Count; i++)
            {
                if (JobIDs[i] == targetId && JobWorkers[i].Equals(username, StringComparison.OrdinalIgnoreCase) && JobStatuses[i] == "ONGOING")
                {
                    matchIndex = i;
                    break;
                }
            }

            if (matchIndex != -1)
            {
                JobStatuses[matchIndex] = "PENDING_VERIFICATION";
                AddNotification(JobEmployers[matchIndex], "FINISHED", "Review Required: '" + username + "' completed '" + JobTitles[matchIndex] + "' (ID: " + JobIDs[matchIndex] + ").");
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
                List<string> personalNotifications = new List<string>();
                foreach (string notif in LiveNotifications)
                {
                    if (notif.StartsWith(username + "|"))
                    {
                        personalNotifications.Add(notif);
                    }
                }

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===============================================================================");
                Console.WriteLine("               NOTIFICATIONS INBOX | TOTAL ALERTS: " + personalNotifications.Count);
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
                    List<string> otherUsersNotifs = new List<string>();
                    foreach (string n in LiveNotifications)
                    {
                        if (!n.StartsWith(username + "|"))
                        {
                            otherUsersNotifs.Add(n);
                        }
                    }

                    LiveNotifications.Clear();
                    foreach (string n in otherUsersNotifs) LiveNotifications.Enqueue(n);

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

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== FOLDER INBOX: " + targetedCategoryCode + " ===");
                Console.WriteLine("-------------------------------------------------------------------------------");

                int displayCount = 0;
                foreach (string notif in personalNotifications)
                {
                    string[] parts = notif.Split('|');
                    if (parts[1] == targetedCategoryCode)
                    {
                        Console.WriteLine(" * " + parts[2]);
                        displayCount++;
                    }
                }

                if (displayCount == 0)
                {
                    Console.WriteLine("No notifications in this folder.");
                }

                Console.WriteLine("-------------------------------------------------------------------------------");
                Console.ResetColor();
                Pause();
            }
        }

        static void AddNotification(string target, string category, string message)
        {
            LiveNotifications.Enqueue(target + "|" + category + "|" + message);
            SaveData();
        }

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
                foreach (string log in TransactionHistory)
                {
                    string[] p = log.Split('|');
                    Console.WriteLine(" -> ID: " + p[0] + " | Job: " + p[1] + " | Worker: " + p[2] + " | Paid: PHP " + p[3] + " | Rating: " + p[4]);
                }
            }
            Pause();
        }

        // ==========================================
        // ACCESS CONTROL & STORAGE UTILITIES
        // ==========================================
        static string LoginPortal()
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

                    string matchedUser = "";
                    for (int i = 0; i < UserNames.Count; i++)
                    {
                        if (UserNames[i].Equals(u, StringComparison.OrdinalIgnoreCase) && UserPasswords[i] == p)
                        {
                            matchedUser = UserNames[i];
                            break;
                        }
                    }

                    if (matchedUser != "") return matchedUser;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[!] Invalid credentials.");
                    Console.ResetColor();
                    Pause();
                }
                else if (choice == 2)
                {
                    Console.Write("Choose Username: ");
                    string u = Console.ReadLine().Trim();

                    bool exists = false;
                    for (int i = 0; i < UserNames.Count; i++)
                    {
                        if (UserNames[i].Equals(u, StringComparison.OrdinalIgnoreCase))
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists)
                    {
                        Console.WriteLine("[!] Username taken.");
                        Pause();
                        continue;
                    }
                    Console.Write("Choose Password: ");
                    string p = Console.ReadLine().Trim();

                    UserNames.Add(u);
                    UserPasswords.Add(p);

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
            List<string> userLines = new List<string>();
            for (int i = 0; i < UserNames.Count; i++)
                userLines.Add(UserNames[i] + "," + UserPasswords[i]);
            File.WriteAllLines("users_universal.txt", userLines);

            List<string> jobLines = new List<string>();
            for (int i = 0; i < JobIDs.Count; i++)
                jobLines.Add(JobIDs[i] + "|" + JobTitles[i] + "|" + JobBudgets[i] + "|" + JobEmployers[i] + "|" + JobWorkers[i] + "|" + JobStatuses[i] + "|" + JobRatings[i]);
            File.WriteAllLines("jobs_universal.txt", jobLines);

            File.WriteAllLines("notifications_universal.txt", LiveNotifications.ToArray());
            File.WriteAllLines("history_universal.txt", TransactionHistory.ToArray());
        }

        static void LoadData()
        {
            if (File.Exists("users_universal.txt"))
            {
                UserNames.Clear();
                UserPasswords.Clear();
                foreach (string line in File.ReadAllLines("users_universal.txt"))
                {
                    string[] p = line.Split(',');
                    if (p.Length == 2)
                    {
                        UserNames.Add(p[0]);
                        UserPasswords.Add(p[1]);
                    }
                }
            }
            if (File.Exists("jobs_universal.txt"))
            {
                JobIDs.Clear();
                JobTitles.Clear();
                JobBudgets.Clear();
                JobEmployers.Clear();
                JobWorkers.Clear();
                JobStatuses.Clear();
                JobRatings.Clear();
                foreach (string line in File.ReadAllLines("jobs_universal.txt"))
                {
                    string[] p = line.Split('|');
                    if (p.Length == 7)
                    {
                        JobIDs.Add(p[0]);
                        JobTitles.Add(p[1]);
                        JobBudgets.Add(p[2]);
                        JobEmployers.Add(p[3]);
                        JobWorkers.Add(p[4]);
                        JobStatuses.Add(p[5]);
                        JobRatings.Add(p[6]);
                    }
                }
            }
            if (File.Exists("notifications_universal.txt"))
            {
                LiveNotifications.Clear();
                foreach (string line in File.ReadAllLines("notifications_universal.txt"))
                    if (!string.IsNullOrWhiteSpace(line)) LiveNotifications.Enqueue(line);
            }
            if (File.Exists("history_universal.txt"))
            {
                TransactionHistory.Clear();
                string[] lines = File.ReadAllLines("history_universal.txt");
                for (int i = lines.Length - 1; i >= 0; i--)
                {
                    if (!string.IsNullOrWhiteSpace(lines[i]))
                        TransactionHistory.Push(lines[i]);
                }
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
