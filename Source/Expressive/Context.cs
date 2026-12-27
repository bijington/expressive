
using Expressive.Exceptions;
using Expressive.Expressions;
using Expressive.Functions;
using Expressive.Functions.Conversion;
using Expressive.Functions.Date;
using Expressive.Functions.Logical;
using Expressive.Functions.Mathematical;
using Expressive.Functions.Relational;
using Expressive.Functions.Statistical;
using Expressive.Functions.String;
using Expressive.Operators;
using Expressive.Operators.Additive;
using Expressive.Operators.Bitwise;
using Expressive.Operators.Conditional;
using Expressive.Operators.Grouping;
using Expressive.Operators.Logical;
using Expressive.Operators.Multiplicative;
using Expressive.Operators.Relational;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Expressive
{
    /// <summary>
    /// Represents context related details about compiling and evaluating an <see cref="IExpression"/>.
    /// </summary>
    public class Context
    {
        internal const char DateSeparator = '#';
        internal const char ParameterSeparator = ',';

        #region Fields

        // TODO: Perhaps this knowledge is better held under specific expression compilers? Or is that a level too far?
        private sealed class FunctionMetadata : IFunctionMetadata
        {
            public string Name
            {
                get;
            }

            internal FunctionMetadata(string name) => this.Name = name;
        }

        private readonly struct FunctionRegistration
        {
            internal readonly Func<IExpression[], IDictionary<string, object>, object> Invoke;
            internal readonly TypedFunction Typed;

            internal FunctionRegistration(Func<IExpression[], IDictionary<string, object>, object> invoke, TypedFunction typed = null)
            {
                this.Invoke = invoke;
                this.Typed = typed;
            }
        }

        // Only stateless built-in operators belong here. Each context owns its mutable lookup.
        private static readonly Dictionary<string, IOperator> BuiltInOperators = CreateBuiltInOperators();
        private static readonly string[] BuiltInOperatorNames = BuiltInOperators.Keys.OrderByDescending(k => k.Length).ToArray();

        private const int BuiltInFunctionCount = 66;
        private string[] functionNames;
        private string[] operatorNames;
        private readonly IDictionary<string, FunctionRegistration> registeredFunctions;
        private readonly IDictionary<string, IOperator> registeredOperators;

        #endregion

        #region Properties

        internal ExpressiveOptions Options
        {
            get;
        }

        internal bool CheckedArithmetic => (this.Options & ExpressiveOptions.CheckedArithmetic) != 0;

        internal CultureInfo CurrentCulture
        {
            get;
        }

        internal CultureInfo DecimalCurrentCulture
        {
            get;
        }

        internal char DecimalSeparator
        {
            get;
        }

        /// <summary>
        /// Gets the currently registered functions described by <see cref="IFunctionMetadata"/>.
        /// </summary>
        public IEnumerable<IFunctionMetadata> RegisteredFunctions => this.registeredFunctions.Keys.Select(name => new FunctionMetadata(name));

        /// <summary>
        /// Gets the currently registered operators described by <see cref="IOperatorMetadata"/>.
        /// </summary>
        public IEnumerable<IOperatorMetadata> RegisteredOperators => this.registeredOperators.Values.Distinct();

        internal string[] FunctionNames =>
            this.functionNames ?? (this.functionNames = this.registeredFunctions.Keys.OrderByDescending(k => k.Length).ToArray());

        internal string[] OperatorNames =>
            this.operatorNames ?? (this.operatorNames = this.registeredOperators.Keys.OrderByDescending(k => k.Length).ToArray());

        private bool IsCaseInsensitiveEqualityEnabled =>
#pragma warning disable 618 // As it is our own warning this is safe enough until we actually get rid
            (Options & (ExpressiveOptions.IgnoreCase | ExpressiveOptions.IgnoreCaseForEquality)) != 0;
#pragma warning restore 618

        internal StringComparison EqualityStringComparison => IsCaseInsensitiveEqualityEnabled
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        internal bool IsCaseInsensitiveParsingEnabled =>
#pragma warning disable 618 // As it is our own warning this is safe enough until we actually get rid
            (Options & (ExpressiveOptions.IgnoreCase | ExpressiveOptions.IgnoreCaseForParsing)) != 0;
#pragma warning restore 618

        internal IEqualityComparer<string> ParsingStringComparer => IsCaseInsensitiveParsingEnabled
            ? StringComparer.OrdinalIgnoreCase
            : (IEqualityComparer<string>)EqualityComparer<string>.Default;

        internal StringComparison ParsingStringComparison => IsCaseInsensitiveParsingEnabled
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Context"/> class with the specified <paramref name="options"/>.
        /// </summary>
        /// <param name="options">The <see cref="ExpressiveOptions"/> to use when evaluating.</param>
        public Context(ExpressiveOptions options) : this(options, CultureInfo.CurrentCulture, CultureInfo.InvariantCulture)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Context"/> class with the specified <paramref name="options"/>.
        /// </summary>
        /// <param name="options">The <see cref="ExpressiveOptions"/> to use when evaluating.</param>
        /// <param name="mainCurrentCulture">The <see cref="CultureInfo"/> for use in general parsing/conversions.</param>
        /// <param name="decimalCurrentCulture">The <see cref="CultureInfo"/> for use in decimal parsing/conversions.</param>
        public Context(ExpressiveOptions options, CultureInfo mainCurrentCulture, CultureInfo decimalCurrentCulture)
        {
            Options = options;

            this.CurrentCulture = mainCurrentCulture ?? throw new ArgumentNullException(nameof(mainCurrentCulture));
            // For now we will ignore any specific cultures but keeping it in a single place to simplify changing later if required.
            this.DecimalCurrentCulture = decimalCurrentCulture ?? throw new ArgumentNullException(nameof(decimalCurrentCulture));

            DecimalSeparator = Convert.ToChar(this.DecimalCurrentCulture.NumberFormat.NumberDecimalSeparator, this.DecimalCurrentCulture);
            this.registeredFunctions = new Dictionary<string, FunctionRegistration>(BuiltInFunctionCount, this.ParsingStringComparer);
            this.registeredOperators = new Dictionary<string, IOperator>(BuiltInOperators, this.ParsingStringComparer);
            this.operatorNames = BuiltInOperatorNames;

            #region Functions
            // Conversion
            this.RegisterFunction(new DateFunction());
            this.RegisterFunction(new DecimalFunction());
            this.RegisterFunction(new DoubleFunction());
            this.RegisterFunction(new IntegerFunction());
            this.RegisterFunction(new LongFunction());
            this.RegisterFunction(new StringFunction());
            // Date
            this.RegisterFunction(new AddDaysFunction());
            this.RegisterFunction(new AddHoursFunction());
            this.RegisterFunction(new AddMillisecondsFunction());
            this.RegisterFunction(new AddMinutesFunction());
            this.RegisterFunction(new AddMonthsFunction());
            this.RegisterFunction(new AddSecondsFunction());
            this.RegisterFunction(new AddYearsFunction());
            this.RegisterFunction(new DayOfFunction());
            this.RegisterFunction(new DaysBetweenFunction());
            this.RegisterFunction(new HourOfFunction());
            this.RegisterFunction(new HoursBetweenFunction());
            this.RegisterFunction(new MillisecondOfFunction());
            this.RegisterFunction(new MillisecondsBetweenFunction());
            this.RegisterFunction(new MinuteOfFunction());
            this.RegisterFunction(new MinutesBetweenFunction());
            this.RegisterFunction(new MonthOfFunction());
            this.RegisterFunction(new SecondOfFunction());
            this.RegisterFunction(new SecondsBetweenFunction());
            this.RegisterFunction(new YearOfFunction());
            // Mathematical
            this.RegisterFunction(new AbsFunction());
            this.RegisterFunction(new AcosFunction());
            this.RegisterFunction(new AsinFunction());
            this.RegisterFunction(new AtanFunction());
            this.RegisterFunction(new CeilingFunction());
            this.RegisterFunction(new CosFunction());
            this.RegisterFunction(new CountFunction());
            this.RegisterFunction(new ExpFunction());
            this.RegisterFunction(new FloorFunction());
            this.RegisterFunction(new IEEERemainderFunction());
            this.RegisterFunction(new Log10Function());
            this.RegisterFunction(new LogFunction());
            this.RegisterFunction(new PowFunction());
            this.RegisterFunction(new RandomFunction());
            this.RegisterFunction(new RoundFunction());
            this.RegisterFunction(new SignFunction());
            this.RegisterFunction(new SinFunction());
            this.RegisterFunction(new SqrtFunction());
            this.RegisterFunction(new SumFunction());
            this.RegisterFunction(new TanFunction());
            this.RegisterFunction(new TruncateFunction());
            // Mathematical Constants
            this.RegisterFunction(new EFunction());
            this.RegisterFunction(new PIFunction());
            // Logical
            this.RegisterFunction(new IfFunction());
            this.RegisterFunction(new InFunction());
            // Relational
            this.RegisterFunction(new MaxFunction());
            this.RegisterFunction(new MinFunction());
            // Statistical
            this.RegisterFunction(new AverageFunction());
            this.RegisterFunction(new MeanFunction());
            this.RegisterFunction(new MedianFunction());
            this.RegisterFunction(new ModeFunction());
            // String
            this.RegisterFunction(new ContainsFunction());
            this.RegisterFunction(new EndsWithFunction());
            this.RegisterFunction(new LengthFunction());
            this.RegisterFunction(new PadLeftFunction());
            this.RegisterFunction(new PadRightFunction());
            this.RegisterFunction(new RegexFunction());
            this.RegisterFunction(new StartsWithFunction());
            this.RegisterFunction(new SubstringFunction());
            this.RegisterFunction(new ConcatFunction());
            this.RegisterFunction(new IndexOfFunction());
            #endregion
        }

        #endregion

        #region Public Methods

        /// <summary>Registers a typed function. Set force to replace an existing registration.</summary>
        public void RegisterTypedFunction(string name, ExpressionCallback evaluate, bool force = false)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("A function name is required.", nameof(name));
            }

            if (evaluate is null)
            {
                throw new ArgumentNullException(nameof(evaluate));
            }

            this.RegisterFunction(new CallbackFunction(name, evaluate), force);
        }

        /// <summary>Registers a reusable typed function.</summary>
        public void RegisterTypedFunction(ITypedFunction function, bool force = false)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            this.RegisterTypedFunction(function.Name, function.Evaluate, force);
        }

        /// <summary>Registers an infix operator or, with operandCount set to one, a prefix operator.</summary>
        public void RegisterTypedOperator(string tag, OperatorPrecedence precedence, ExpressionCallback evaluate,
            int operandCount = 2, bool force = false)
        {
            if (tag is null)
            {
                throw new ArgumentNullException(nameof(tag));
            }

            if (string.IsNullOrWhiteSpace(tag))
            {
                throw new ArgumentException("An operator tag is required.", nameof(tag));
            }

            if (precedence <= OperatorPrecedence.Minimum || precedence >= OperatorPrecedence.ParenthesisOpen)
            {
                throw new ArgumentOutOfRangeException(nameof(precedence));
            }

            if (evaluate is null)
            {
                throw new ArgumentNullException(nameof(evaluate));
            }

            if (operandCount != 1 && operandCount != 2)
            {
                throw new ArgumentOutOfRangeException(nameof(operandCount));
            }

            this.RegisterOperator(new CallbackOperator(tag, precedence, evaluate, operandCount), force);
        }

        /// <summary>Registers a reusable typed operator.</summary>
        public void RegisterTypedOperator(ITypedOperator op, bool force = false)
        {
            if (op is null)
            {
                throw new ArgumentNullException(nameof(op));
            }

            this.RegisterTypedOperator(op.Tag, op.Precedence, op.Evaluate, op.OperandCount, force);
        }

        /// <summary>
        /// Registers the supplied <paramref name="function"/> for use within compiling and evaluating an <see cref="Expression"/>.
        /// </summary>
        /// <param name="functionName">The name of the function to register.</param>
        /// <param name="function">A <see cref="Func{T}"/> to perform the function evaluation.</param>
        /// <param name="force">Whether to forcefully override any existing function.</param>
        public void RegisterFunction(string functionName, Func<IExpression[], IDictionary<string, object>, object> function, bool force = false)
        {
            this.CheckForExistingFunctionName(functionName, force);

            this.functionNames = null;
            this.registeredFunctions[functionName] = new FunctionRegistration(function);
        }

        /// <summary>
        /// Registers the supplied <paramref name="function"/> for use within compiling and evaluating an <see cref="Expression"/>.
        /// </summary>
        /// <param name="function">The <see cref="IFunction"/> to perform the function evaluation.</param>
        /// <param name="force">Whether to forcefully override any existing function.</param>
        public void RegisterFunction(IFunction function, bool force = false)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            var name = function.Name;
            this.CheckForExistingFunctionName(name, force);
            this.functionNames = null;
            this.registeredFunctions[name] = function is TypedFunction typed
                ? new FunctionRegistration(null, typed)
                : new FunctionRegistration(this.BindLegacyFunction(function));
        }

        /// <summary>
        /// Registers the supplied <paramref name="op"/> for use within compiling and evaluating an <see cref="Expression"/>.
        /// </summary>
        /// <param name="op">The <see cref="IOperator"/> implementation to register.</param>
        /// <param name="force">Whether to forcefully override any existing <see cref="IOperator"/>.</param>
        /// <remarks>
        /// Please if you are calling this with your own <see cref="IOperator"/> implementations do seriously consider raising an issue to add it in to the general framework:
        /// https://github.com/bijington/expressive
        /// </remarks>
        public void RegisterOperator(IOperator op, bool force = false)
        {
            if (op is null)
            {
                throw new ArgumentNullException(nameof(op));
            }

            foreach (var tag in op.Tags)
            {
                if (!force && this.registeredOperators.ContainsKey(tag))
                {
                    throw new OperatorNameAlreadyRegisteredException(tag);
                }

                this.operatorNames = null;
                this.registeredOperators[tag] = op;
            }
        }

        /// <summary>
        /// Removes the function from the available set of functions when evaluating.
        /// </summary>
        /// <param name="functionName">The name of the function to remove.</param>
        public void UnregisterFunction(string functionName)
        {
            if (this.registeredFunctions.Remove(functionName))
            {
                this.functionNames = null;
            }
        }

        /// <summary>
        /// Removes the operator from the available set of operators when evaluating.
        /// </summary>
        /// <param name="tag">The tag of the operator to remove.</param>
        public void UnregisterOperator(string tag)
        {
            if (this.registeredOperators.Remove(tag))
            {
                this.operatorNames = null;
            }
        }

        #endregion

        #region Internal Methods

        internal bool TryGetFunction(string functionName, out Func<IExpression[], IDictionary<string, object>, object> value, out TypedFunction typed)
        {
            var found = this.registeredFunctions.TryGetValue(functionName, out var registration);
            value = registration.Invoke;
            typed = registration.Typed;
            return found;
        }

        internal bool TryGetOperator(string operatorName, out IOperator value)
        {
            return this.registeredOperators.TryGetValue(operatorName, out value);
        }

        #endregion

        #region Private Methods

        // A legacy instance may be registered in several contexts. Use one private
        // gate per instance without keeping discarded extensions alive.
        private static class LegacyFunctions
        {
            [ThreadStatic]
            internal static int Depth;

            internal static readonly ConditionalWeakTable<IFunction, object> Gates = new ConditionalWeakTable<IFunction, object>();
        }

        private Func<IExpression[], IDictionary<string, object>, object> BindLegacyFunction(IFunction function)
        {
            var gate = LegacyFunctions.Gates.GetOrCreateValue(function);
            return (parameters, variables) =>
            {
                // Nested legacy functions can be called in opposite orders. Never
                // wait for a second instance while holding another instance's gate.
                bool entered = false;
                try
                {
                    if (LegacyFunctions.Depth == 0)
                    {
                        Monitor.Enter(gate, ref entered);
                    }
                    else if (!(entered = Monitor.TryEnter(gate)))
                    {
                        throw new InvalidOperationException("A nested legacy function is already in use. Use independent instances or typed functions for concurrent evaluation.");
                    }

                    LegacyFunctions.Depth++;
                    var previous = function.Variables;
                    try
                    {
                        function.Variables = variables;
                        return function.Evaluate(parameters, this);
                    }
                    finally
                    {
                        function.Variables = previous;
                    }
                }
                finally
                {
                    if (entered)
                    {
                        LegacyFunctions.Depth--;
                        Monitor.Exit(gate);
                    }
                }
            };
        }

        private static Dictionary<string, IOperator> CreateBuiltInOperators()
        {
            var operators = new Dictionary<string, IOperator>();
            void Add(IOperator op)
            {
                foreach (var tag in op.Tags)
                {
                    operators.Add(tag, op);
                }
            }

            // Additive
            Add(new PlusOperator());
            Add(new SubtractOperator());
            // Bitwise
            Add(new BitwiseAndOperator());
            Add(new BitwiseOrOperator());
            Add(new BitwiseExclusiveOrOperator());
            Add(new LeftShiftOperator());
            Add(new RightShiftOperator());
            // Conditional
            Add(new NullCoalescingOperator());
            // Grouping
            Add(new ParenthesisCloseOperator());
            Add(new ParenthesisOpenOperator());
            // Logic
            Add(new AndOperator());
            Add(new NotOperator());
            Add(new OrOperator());
            // Multiplicative
            Add(new DivideOperator());
            Add(new ModulusOperator());
            Add(new MultiplyOperator());
            // Relational
            Add(new EqualOperator());
            Add(new GreaterThanOperator());
            Add(new GreaterThanOrEqualOperator());
            Add(new LessThanOperator());
            Add(new LessThanOrEqualOperator());
            Add(new NotEqualOperator());
            return operators;
        }

        private void CheckForExistingFunctionName(string functionName, bool force)
        {
            if (!force && this.registeredFunctions.ContainsKey(functionName))
            {
                throw new FunctionNameAlreadyRegisteredException(functionName);
            }
        }

        #endregion
    }
}
