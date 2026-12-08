module aoc_2026_day7

open System.IO
open MathNet.Numerics.LinearAlgebra
open aoc_utils
open aoc_types

let (|IsBetween|_|) = function
    | RegexMatch @"^(\w+) is between (\w+) and (\w+)$" [ _; a; b; c ] -> Some(a, b, c)
    | _ -> None

let (|IsFrom|_|) = function
    | RegexMatch @"^(\w+) is ([+-]?\d+),([+-]?\d+) from (\w+)$" [ _; a; x; y; b ] -> Some(a, DblPoint2D(float x, float y), b)
    | _ -> None

let (|IsAt|_|) = function
    | RegexMatch @"^(\w+) is at (\d+),(\d+)$" [ _; a; x; y ] -> Some(a, DblPoint2D(float x, float y))
    | _ -> None

exception FormatNotRecognised of string

let parseLine line =
    match line with
    | IsBetween(a, b, c) -> a, Between(a, b, c)
    | IsFrom(a, b, c) -> a, From(a, b, c)
    | IsAt(a, b) -> a, At(a, b)
    | _ -> raise (FormatNotRecognised($"didn't recognise format of {line}"))

let private parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map parseLine

let cheat (instructions: (string * MapInstr) list) =
    let getVars = function
        | At (a, _) -> [ a ]
        | Between (a, b, c) -> [ a; b; c ]
        | From (a, _, c) -> [ a; c ]

    let variables =
        instructions
        |> List.collect (snd >> getVars)
        |> List.distinct
        |> Array.ofList

    let colIndex = variables |> Array.mapi (fun i name -> name, i) |> Map.ofArray
    let rows = variables.Length
    let cols = variables.Length

    let A = DenseMatrix.zero<float> rows cols
    let B = DenseMatrix.zero<float> rows 2

    instructions
    |> List.iteri (fun r (_, instr) ->
        match instr with
        | At (a, pt) ->
            B.[r, 0] <- pt.X
            B.[r, 1] <- pt.Y
            A.[r, colIndex.[a]] <- 1.0
        | Between (a, b, c) ->
            // 2a - b - c = 0
            A.[r, colIndex.[a]] <- 2.0
            A.[r, colIndex.[b]] <- -1.0
            A.[r, colIndex.[c]] <- -1.0
        | From (a, delta, c) ->
            // a - c = delta
            B.[r, 0] <- delta.X
            B.[r, 1] <- delta.Y
            A.[r, colIndex.[a]] <- 1.0
            A.[r, colIndex.[c]] <- -1.0)

    let svd = A.Svd(true)
    let utB = svd.U.TransposeThisAndMultiply(B)
    let invS_utB = DenseMatrix.zero<float> cols 2

    for i = 0 to svd.S.Count - 1 do
        if svd.S.[i] > 1e-9 then
            invS_utB.[i, 0] <- utB.[i, 0] / svd.S.[i]
            invS_utB.[i, 1] <- utB.[i, 1] / svd.S.[i]

    let solution = svd.VT.TransposeThisAndMultiply(invS_utB)

    variables
    |> Array.mapi (fun i name -> name, DblPoint2D(solution.[i, 0], solution.[i, 1]))
    |> Map.ofArray

let private solvePart1 input =
    let system = cheat (input |> Seq.toList)
    system["SHOVEL"]

let private solvePart2 input =
    let system = cheat (input |> Seq.toList)
    system["X"]

let main = 7 |> gasGasGas solvePart1 solvePart2 parseInput
