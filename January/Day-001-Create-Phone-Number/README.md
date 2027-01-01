# Day 001 - Create Phone Number

- **Date:** January 1, 2027
- **Platform:** Daily Coding | https://daily-coding.dev/challenge
- **Difficulty:** Easy
- **Language:** C#
- **Topics:** Strings, Arrays, Loops, Substring

## Problem

Create a method that formats an array of 10 digits as a US phone number.

- Implement `CreatePhoneNumber(numbers)`.
- The array contains exactly 10 digits, each between 0 and 9.
- Return the digits in this format: `(123) 456-7890`.

**Example:**

`[1,2,3,4,5,6,7,8,9,0]` → `(123) 456-7890`

The output is compared character by character, so formatting matters, including spaces, parentheses, hyphens, and leading zeros.


# What I Learned

1- To convert all numbers into one string variable, I used to:
- Declare an empty string variable.
- Add a `for` loop to access every number in the array.
- Convert each element in the array to a string using `.ToString()` and add it to the previously declared string variable.

2- To extract pieces of the string to get the exact output format requested in the challenge, I used `.Substring()`. This is its format:

`variableName.Substring(startingIndex, length)`

3- `return` to return the value of the method.


## Solution

See `Program.cs`.
https://daily-coding.dev/challenge
