module aoc_2026_day1

open System.IO
open aoc_utils

let private parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map int

let private solvePart1 (input: int seq) =
    input
    |> Seq.countBy id
    |> Seq.sortByDescending snd
    |> Seq.map fst
    |> Seq.take 3
    |> Seq.fold (*) 1

let private solvePart2 input =
    input
    |> Seq.countBy id
    |> Seq.sortBy snd
    |> Seq.map fst
    |> Seq.take 3
    |> Seq.fold (*) 1

let main = 1 |> gasGasGas solvePart1 solvePart2 parseInput
