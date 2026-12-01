open System.IO

let convertToIntSeq (input: string[]) =
    input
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

let inputLines = File.ReadAllLines("Data/input.day1.txt")
let input = convertToIntSeq inputLines

let partOneAns = solvePart1 input
printfn $"Day 1; Part 1: %i{partOneAns}"

let partTwoAns = solvePart2 input
printfn $"Day 1; Part 2: %i{partTwoAns}"

