module aoc_2026_day7

open System.IO
open aoc_utils
open aoc_types

let (|IsBetween|_|) = function
    | RegexMatch @"^(\w+) is between (\w+) and (\w+)$" [ _; a; b; c ] -> Some(a, b, c)
    | _ -> None

let (|IsFrom|_|) = function
    | RegexMatch @"^(\w+) is ([+-]?\d+),([+-]?\d+) from (\w+)$" [ _; a; x; y; b ] -> Some(a, int x, int y, b)
    | _ -> None

let (|IsAt|_|) = function
    | RegexMatch @"^(\w+) is at (\d+),(\d+)$" [ _; a; x; y ] -> Some(a, int x, int y)
    | _ -> None

let parseLine line =
    match line with
    | IsBetween(a, b, c) -> Between(a, b, c)
    | IsFrom(a, x, y, b) -> From(a, x, y, b)
    | IsAt(a, x, y) -> At(a, x, y)

let private parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map parseLine

let private solvePart1 input = 0
let private solvePart2 input = 0

let main = 1 |> gasGasGas solvePart1 solvePart2 parseInput
