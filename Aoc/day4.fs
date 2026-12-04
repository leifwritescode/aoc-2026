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

// a group may be something like ??rgb or ??? or ?r?
// ??? is always true, as it can be anything
// ??r would be true, as it has the one character
// ??rgb would be false, as it has 3 and is therefore not an isolated section of the barcode
// we also can't guarantee that form, for example ???rrr would be truthy, but it has 3 characters so we want distinct
// the filter -> distinct -> length <= 1 captures this, but is clearly heavy.
// sorting would be heavier
let rec private findShortestRepetition n (barcode: char seq) =
    let unzipped =
        match n with
            | 1 -> seq { barcode }
            | _ -> barcode |> unzipByNth n
    let shortest =
        unzipped
        |> Seq.forall (fun x -> x |> Seq.where (fun y -> y <> '?') |> Seq.distinct |> Seq.length <= 1)
    if shortest then n
    else barcode |> findShortestRepetition (n + 1)

let private solvePart1 input =
    input
    |> Seq.sumBy (fun x -> x |> findShortestRepetition 1)

let private solvePart2 (input: char seq seq) =
    input
    |> Seq.concat
    |> findShortestRepetition 1

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 4
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
