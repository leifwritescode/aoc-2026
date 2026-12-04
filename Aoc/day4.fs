module aoc_2026_day4

open System.IO
open System.Linq
open aoc_utils

let private parseInput fileName =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map seq<char>

let private unzipByNth (n: int) (chars: char seq) =
    chars
    |> Seq.indexed
    |> Seq.groupBy (fun (i, _) -> i % n)
    |> Seq.map (fun (_, s) -> s |> Seq.map snd)

// oops all ?s -> true
// length = 1 -> true (this is functionally the same as oops all ?s, as that would result in a length of 1 as well)
// length = 2 and one character is a question mark -> true
// else false
let private isSubsectionValid (subsection: char seq) =
    let distinct = subsection |> Seq.distinct
    let length = distinct |> Seq.length
    match length with
    | 1 -> true
    | 2 -> distinct.Contains('?')
    | _ -> false

let rec private findShortestRepetition n (barcode: char seq) =
    let shortest = barcode |> unzipByNth n |> Seq.forall isSubsectionValid
    if shortest then n
    else barcode |> findShortestRepetition (n + 1)

let private solvePart1 input =
    input
    |> Seq.sumBy (findShortestRepetition 1)

let private solvePart2 (input: char seq seq) =
    input
    |> Seq.concat
    |> findShortestRepetition 1

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 4
    let input = withStopwatch strParse parseInput strFileName
    printfn $"{input |> Seq.concat |> Seq.length}"
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
