// =============================================================
// INTERPRETER PATTERN — Quiz Scoring Formula
// =============================================================
// Scenario: Instructors define scoring formulas like
// "quiz1 + quiz2 + midterm * 2". The Interpreter evaluates
// these expressions to compute final scores.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Interpreter
{
    // ── Context (variables) ────────────────────────────────────
    public class ScoreContext
    {
        private readonly Dictionary<string, double> _scores = new();

        public void SetScore(string variable, double value) =>
            _scores[variable] = value;

        public double GetScore(string variable) =>
            _scores.ContainsKey(variable)
                ? _scores[variable]
                : throw new KeyNotFoundException($"Score '{variable}' not found.");
    }

    // ── Abstract Expression ────────────────────────────────────
    public interface IExpression
    {
        double Interpret(ScoreContext context);
    }

    // ── Terminal Expression: Variable (e.g., "quiz1") ──────────
    public class ScoreVariable : IExpression
    {
        private readonly string _name;
        public ScoreVariable(string name) => _name = name;

        public double Interpret(ScoreContext context) =>
            context.GetScore(_name);

        public override string ToString() => _name;
    }

    // ── Terminal Expression: Number (e.g., constant 2) ─────────
    public class NumberLiteral : IExpression
    {
        private readonly double _value;
        public NumberLiteral(double value) => _value = value;

        public double Interpret(ScoreContext context) => _value;
        public override string ToString() => _value.ToString();
    }

    // ── Non-Terminal Expressions ───────────────────────────────
    public class AddExpression : IExpression
    {
        private readonly IExpression _left, _right;
        public AddExpression(IExpression left, IExpression right)
        { _left = left; _right = right; }

        public double Interpret(ScoreContext context) =>
            _left.Interpret(context) + _right.Interpret(context);
    }

    public class MultiplyExpression : IExpression
    {
        private readonly IExpression _left, _right;
        public MultiplyExpression(IExpression left, IExpression right)
        { _left = left; _right = right; }

        public double Interpret(ScoreContext context) =>
            _left.Interpret(context) * _right.Interpret(context);
    }

    public class DivideExpression : IExpression
    {
        private readonly IExpression _left, _right;
        public DivideExpression(IExpression left, IExpression right)
        { _left = left; _right = right; }

        public double Interpret(ScoreContext context) =>
            _left.Interpret(context) / _right.Interpret(context);
    }

    // ── Simple Parser (builds expression tree from formula) ────
    public static class FormulaParser
    {
        public static IExpression Parse(string formula)
        {
            // Simple parser: handles "a + b", "a * b", "a + b * c"
            // For production, use a proper parser/tokenizer
            var tokens = formula.Split(' ');
            IExpression result = ParseToken(tokens[0]);

            for (int i = 1; i < tokens.Length - 1; i += 2)
            {
                string op = tokens[i];
                IExpression right = ParseToken(tokens[i + 1]);

                result = op switch
                {
                    "+" => new AddExpression(result, right),
                    "*" => new MultiplyExpression(result, right),
                    "/" => new DivideExpression(result, right),
                    _ => throw new InvalidOperationException($"Unknown operator: {op}")
                };
            }

            return result;
        }

        private static IExpression ParseToken(string token) =>
            double.TryParse(token, out double val)
                ? new NumberLiteral(val)
                : new ScoreVariable(token);
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" INTERPRETER — Quiz Scoring Formula");
            Console.WriteLine("==========================================\n");

            // Set up student scores
            var context = new ScoreContext();
            context.SetScore("quiz1", 85);
            context.SetScore("quiz2", 90);
            context.SetScore("midterm", 78);
            context.SetScore("final", 92);

            Console.WriteLine("  Student scores:");
            Console.WriteLine("    quiz1=85, quiz2=90, midterm=78, final=92\n");

            // Formula 1: Simple sum
            string formula1 = "quiz1 + quiz2";
            var expr1 = FormulaParser.Parse(formula1);
            Console.WriteLine($"  Formula: {formula1}");
            Console.WriteLine($"  Result:  {expr1.Interpret(context)}\n");

            // Formula 2: Weighted
            // (quiz1 + quiz2 + midterm + final) — parsed left-to-right
            string formula2 = "quiz1 + quiz2 + midterm + final";
            var expr2 = FormulaParser.Parse(formula2);
            Console.WriteLine($"  Formula: {formula2}");
            Console.WriteLine($"  Result:  {expr2.Interpret(context)}\n");

            // Formula 3: Build manually for complex weighted formula
            // finalScore = (quiz1 + quiz2) / 2 * 0.3 + midterm * 0.3 + final * 0.4
            Console.WriteLine("  Formula: (quiz1+quiz2)/2 * 0.3 + midterm*0.3 + final*0.4 (manual AST)");
            var quizAvg = new DivideExpression(
                new AddExpression(new ScoreVariable("quiz1"), new ScoreVariable("quiz2")),
                new NumberLiteral(2));
            var quizPart = new MultiplyExpression(quizAvg, new NumberLiteral(0.3));
            var midPart = new MultiplyExpression(new ScoreVariable("midterm"), new NumberLiteral(0.3));
            var finalPart = new MultiplyExpression(new ScoreVariable("final"), new NumberLiteral(0.4));
            var total = new AddExpression(new AddExpression(quizPart, midPart), finalPart);

            Console.WriteLine($"  Result:  {total.Interpret(context):F2}");
        }
    }
}
