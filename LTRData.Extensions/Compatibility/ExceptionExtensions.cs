using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace LTRData.Extensions.Compatibility;

/// <summary>
/// Argument and lifetime checks for targets without the corresponding framework members.
/// These extensions remain available on newer targets for callers compiled against older assemblies.
/// </summary>
public static class ExceptionExtensions
{
    extension(ArgumentNullException)
    {
        /// <summary>Throws if the argument is null.</summary>
        public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }
        }

        /// <summary>Throws if the pointer is null.</summary>
        public static unsafe void ThrowIfNull([NotNull] void* argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }
        }
    }

    extension(ArgumentException)
    {
        /// <summary>Throws if the string is null or empty.</summary>
        public static void ThrowIfNullOrEmpty([NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(argument, paramName);
            if (argument.Length == 0)
            {
                throw new ArgumentException("The value cannot be an empty string.", paramName);
            }
        }

        /// <summary>Throws if the string is null, empty or contains only white space.</summary>
        public static void ThrowIfNullOrWhiteSpace([NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(argument, paramName);
            foreach (var character in argument)
            {
                if (!char.IsWhiteSpace(character))
                {
                    return;
                }
            }

            throw new ArgumentException("The value cannot be an empty string or composed entirely of whitespace.", paramName);
        }
    }

    extension(ArgumentOutOfRangeException)
    {
        /// <summary>Throws if a numeric value is negative.</summary>
        public static void ThrowIfNegative<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : struct, IComparable<T>
        {
            if (IsNegative(value))
            {
                throw new ArgumentOutOfRangeException(paramName, value, "The value must be non-negative.");
            }
        }

        /// <summary>Throws if a numeric value is negative or zero.</summary>
        public static void ThrowIfNegativeOrZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : struct, IComparable<T>
        {
            if (IsNegative(value) || value.CompareTo(default) == 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, "The value must be positive.");
            }
        }

        /// <summary>Throws if a numeric value is zero.</summary>
        public static void ThrowIfZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : struct, IComparable<T>
        {
            if (value.CompareTo(default) == 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, "The value must be non-zero.");
            }
        }

        /// <summary>Throws if the value exceeds the inclusive upper bound.</summary>
        public static void ThrowIfGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : IComparable<T>
        {
            if (value.CompareTo(other) > 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"The value must be less than or equal to {other}.");
            }
        }

        /// <summary>Throws if the value reaches or exceeds the exclusive upper bound.</summary>
        public static void ThrowIfGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : IComparable<T>
        {
            if (value.CompareTo(other) >= 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"The value must be less than {other}.");
            }
        }

        /// <summary>Throws if the value is below the inclusive lower bound.</summary>
        public static void ThrowIfLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : IComparable<T>
        {
            if (value.CompareTo(other) < 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"The value must be greater than or equal to {other}.");
            }
        }

        /// <summary>Throws if the value is at or below the exclusive lower bound.</summary>
        public static void ThrowIfLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : IComparable<T>
        {
            if (value.CompareTo(other) <= 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"The value must be greater than {other}.");
            }
        }
    }

    // Older targets lack INumberBase<T>. Comparison with zero alone loses the sign of zero and NaN.
    private static bool IsNegative<T>(T value) where T : struct, IComparable<T> => value switch
    {
        double number => BitConverter.DoubleToInt64Bits(number) < 0,
        float number => BitConverter.DoubleToInt64Bits(number) < 0,
        decimal number when number == 0 => decimal.GetBits(number)[3] < 0,
        _ => value.CompareTo(default) < 0
    };

    extension(ObjectDisposedException)
    {
        /// <summary>Throws if the instance has been disposed.</summary>
        public static void ThrowIf([DoesNotReturnIf(true)] bool condition, object instance)
        {
            if (condition)
            {
                throw new ObjectDisposedException(instance.GetType().FullName);
            }
        }

        /// <summary>Throws if an object of the specified type has been disposed.</summary>
        public static void ThrowIf([DoesNotReturnIf(true)] bool condition, Type type)
        {
            if (condition)
            {
                throw new ObjectDisposedException(type.FullName);
            }
        }
    }
}
