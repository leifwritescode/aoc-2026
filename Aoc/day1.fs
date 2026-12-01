open System.IO
open aoc_utils

let parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map int

let solvePart1 (input: int seq) =
    input
    |> Seq.countBy id
    |> Seq.sortByDescending snd
    |> Seq.map fst
    |> Seq.take 3
    |> Seq.fold (*) 1

let solvePart2 input =
    input
    |> Seq.countBy id
    |> Seq.sortBy snd
    |> Seq.map fst
    |> Seq.take 3
    |> Seq.fold (*) 1

let input = withStopwatch "Day 1; Parse" parseInput "Data/input.day1.txt"

let partOneAns = withStopwatch "Day 1; Part 1" solvePart1 input
printResult "Day 1; Part 1" partOneAns

let partTwoAns = withStopwatch "Day 1; Part 2" solvePart2 input
printResult "Day 1; Part 2" partTwoAns
