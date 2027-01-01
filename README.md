# C#V Demos

This solution contains demos of the C#V contract verification. Each demo is a small project that builds in a `Verification` configuration, where the verification checks the contracts in the documentation of the code.

| Demo | Description |
|------|-------------|
| [Bank](Bank/README.md) | Code that handles money with exact rational numbers, the `mpq_t` type of MpfrDotNet. |
| [Calendar](Calendar/README.md) | The rules of the Gregorian calendar, and the boundaries where dates often cause bugs. |
| [Sensor](Sensor/README.md) | Code that uses `double`: NaN, the infinities, and the rounding of every operation. |
| [Statistics](Statistics/README.md) | Loops verified with loop invariants, including nested loops, the absence of overflow, the end of a loop, and properties of every element of an array. |

## Requirements

The verification relies on Dafny, which must be installed before building the `Verification` configuration. Follow step 1 of the [setup of the C#V Verification package](https://github.com/C-Sharp-V/Verification#setup) to install Dafny 4.11 and the Z3 solver. The projects already reference the package and enable the verification, so the other steps are not needed.
