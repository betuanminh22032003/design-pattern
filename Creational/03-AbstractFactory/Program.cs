// =============================================================
// ABSTRACT FACTORY PATTERN — LMS Theme UI Components
// =============================================================
// Scenario: Our LMS supports Light and Dark themes. Each theme
// produces a consistent family of UI components (Button, Card,
// NavBar). The Abstract Factory ensures theme consistency.
// =============================================================

using System;

namespace DesignPatterns.Creational.AbstractFactory
{
    // ── Abstract Products ──────────────────────────────────────
    public interface IButton
    {
        void Render();
    }

    public interface ICourseCard
    {
        void Display(string courseName);
    }

    public interface INavBar
    {
        void Show();
    }

    // ── Light Theme Products ───────────────────────────────────
    public class LightButton : IButton
    {
        public void Render() =>
            Console.WriteLine("  [Button] White background, dark text, subtle shadow");
    }

    public class LightCourseCard : ICourseCard
    {
        public void Display(string courseName) =>
            Console.WriteLine($"  [Card] \"{courseName}\" — Light card with gray border");
    }

    public class LightNavBar : INavBar
    {
        public void Show() =>
            Console.WriteLine("  [NavBar] White navbar with blue accent links");
    }

    // ── Dark Theme Products ────────────────────────────────────
    public class DarkButton : IButton
    {
        public void Render() =>
            Console.WriteLine("  [Button] Dark background, neon-green text, glow effect");
    }

    public class DarkCourseCard : ICourseCard
    {
        public void Display(string courseName) =>
            Console.WriteLine($"  [Card] \"{courseName}\" — Dark card with neon border");
    }

    public class DarkNavBar : INavBar
    {
        public void Show() =>
            Console.WriteLine("  [NavBar] Dark navbar with cyan accent links");
    }

    // ── Abstract Factory ───────────────────────────────────────
    public interface ILmsThemeFactory
    {
        IButton CreateButton();
        ICourseCard CreateCourseCard();
        INavBar CreateNavBar();
    }

    // ── Concrete Factories ─────────────────────────────────────
    public class LightThemeFactory : ILmsThemeFactory
    {
        public IButton CreateButton() => new LightButton();
        public ICourseCard CreateCourseCard() => new LightCourseCard();
        public INavBar CreateNavBar() => new LightNavBar();
    }

    public class DarkThemeFactory : ILmsThemeFactory
    {
        public IButton CreateButton() => new DarkButton();
        public ICourseCard CreateCourseCard() => new DarkCourseCard();
        public INavBar CreateNavBar() => new DarkNavBar();
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        // Client only depends on abstractions
        static void RenderDashboard(ILmsThemeFactory factory)
        {
            var navbar = factory.CreateNavBar();
            var card = factory.CreateCourseCard();
            var button = factory.CreateButton();

            navbar.Show();
            card.Display("Design Patterns 101");
            button.Render();
        }

        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" ABSTRACT FACTORY — LMS Theme Components");
            Console.WriteLine("==========================================");

            Console.WriteLine("\n── Light Theme Dashboard ──");
            RenderDashboard(new LightThemeFactory());

            Console.WriteLine("\n── Dark Theme Dashboard ──");
            RenderDashboard(new DarkThemeFactory());

            // To add a "High Contrast" theme:
            // 1. Create HighContrastButton, HighContrastCard, HighContrastNavBar
            // 2. Create HighContrastThemeFactory
            // 3. No changes to RenderDashboard!
        }
    }
}
