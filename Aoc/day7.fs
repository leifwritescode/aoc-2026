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
    | IsBetween(a, b, c) -> a, Between(b, c)
    | IsFrom(a, x, y, b) -> a, From(x, y, b)
    | IsAt(a, x, y) -> a, At(x, y)

let private parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map parseLine
    |> Map

let rec isWhereExactly (instructions: Map<string, MapInstr>) findMe =
    let instruction = instructions[findMe]
    match instruction with
    | At (x = x; y = y) -> IntPoint2D(x, y)
    | Between(b = b; c = c) ->
        let coordsB, coordsC = b |> isWhereExactly instructions, c |> isWhereExactly instructions
        (coordsB + coordsC) / 2
    | From(x = x; y = y; b = b) ->
        let coordsB = b |> isWhereExactly instructions
        coordsB + IntPoint2D(x, y)

let private solvePart1 input =
    "SHOVEL"
    |> isWhereExactly input

let private solvePart2 input =
    IntPoint2D(0,0)

let main = 7 |> gasGasGas solvePart1 solvePart2 parseInput
