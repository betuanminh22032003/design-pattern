// =============================================================
// FACADE PATTERN — Enrollment Facade
// =============================================================
// Scenario: Enrolling a student requires coordinating many
// subsystems. The Facade provides one simple Enroll() call
// that orchestrates everything behind the scenes.
// =============================================================

using System;

namespace DesignPatterns.Structural.Facade
{
    // ── Subsystem Classes ──────────────────────────────────────
    public class PrerequisiteChecker
    {
        public bool Check(string studentId, string courseId)
        {
            Console.WriteLine($"  [Prerequisites] Checking {studentId} for {courseId}... ✓ Passed");
            return true;
        }
    }

    public class PaymentProcessor
    {
        public bool ProcessPayment(string studentId, decimal amount)
        {
            Console.WriteLine($"  [Payment] Charging ${amount:F2} for {studentId}... ✓ Success");
            return true;
        }
    }

    public class StudentRecordService
    {
        public void CreateEnrollmentRecord(string studentId, string courseId)
        {
            Console.WriteLine($"  [Records] Created enrollment: {studentId} → {courseId}");
        }
    }

    public class CourseAccessManager
    {
        public void GrantAccess(string studentId, string courseId)
        {
            Console.WriteLine($"  [Access] Granted {studentId} access to {courseId}");
        }
    }

    public class NotificationService
    {
        public void SendWelcomeEmail(string studentId, string courseId)
        {
            Console.WriteLine($"  [Email] Welcome email sent to {studentId} for {courseId}");
        }
    }

    // ── Facade ─────────────────────────────────────────────────
    public class EnrollmentFacade
    {
        private readonly PrerequisiteChecker _prereqs;
        private readonly PaymentProcessor _payment;
        private readonly StudentRecordService _records;
        private readonly CourseAccessManager _access;
        private readonly NotificationService _notifications;

        public EnrollmentFacade()
        {
            _prereqs = new PrerequisiteChecker();
            _payment = new PaymentProcessor();
            _records = new StudentRecordService();
            _access = new CourseAccessManager();
            _notifications = new NotificationService();
        }

        // ONE simple method hides all the complexity
        public bool Enroll(string studentId, string courseId, decimal price)
        {
            Console.WriteLine($"\n→ Enrolling {studentId} in {courseId}...\n");

            if (!_prereqs.Check(studentId, courseId))
                return false;

            if (!_payment.ProcessPayment(studentId, price))
                return false;

            _records.CreateEnrollmentRecord(studentId, courseId);
            _access.GrantAccess(studentId, courseId);
            _notifications.SendWelcomeEmail(studentId, courseId);

            Console.WriteLine($"\n  ✅ Enrollment complete!");
            return true;
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(" FACADE — Enrollment Facade");
            Console.WriteLine("=====================================");

            var enrollment = new EnrollmentFacade();

            // ONE call instead of coordinating 5 subsystems manually
            enrollment.Enroll("STU001", "CS301-DesignPatterns", 199.99m);
            enrollment.Enroll("STU002", "CS201-DataStructures", 149.99m);
        }
    }
}
