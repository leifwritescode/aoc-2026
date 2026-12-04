module aoc_2026_day4

open System.IO
open System.Linq
open aoc_utils

let private parseInput fileName =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map seq<char>

let private unzipByNth (chars: char seq) (n: int) =
    chars
    |> Seq.indexed
    |> Seq.groupBy (fun (i, _) -> i % n)
    |> Seq.map (fun (_, s) -> s |> Seq.map snd)

let rec private findShortestRepetition (barcode: char seq) n =
    let unzipped =
        match n with
            | 1 -> seq { barcode }
            | _ -> unzipByNth barcode n
    let shortest =
        unzipped
        |> Seq.forall (fun x -> x |> Seq.where (fun y -> y <> '?') |> Seq.distinct |> Seq.length <= 1)
    if shortest then n
    else findShortestRepetition barcode (n + 1)

let private solvePart1 input =
    input
    |> Seq.sumBy (fun x -> findShortestRepetition x 1)

let private solvePart2 input =
    0

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 4
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
