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

let strFileName, strParse, strPart1, strPart2 = getStrings 1

let input = withStopwatch strParse parseInput strFileName

let partOneAns = withStopwatch strPart1 solvePart1 input
printResult strPart1 partOneAns

let partTwoAns = withStopwatch strPart2 solvePart2 input
printResult strPart2 partTwoAns
