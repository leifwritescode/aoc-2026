module aoc_2026_day2

open System.IO
open aoc_utils

// gives us a mapping of 0-5 for roygbv in the source data
let waypoints =
    ['r'; 'o'; 'y'; 'g'; 'b'; 'v']
    |> List.indexed
    |> List.map (fun (i, c) -> c, i)
    |> Map.ofList

// for part two, this is the order in which we process instructions such that we always process the most valuable
let priority =
    [ 'r'; 'v'; 'b'; 'g'; 'y'; 'o']
    |> List.indexed
    |> List.map (fun (i, c) -> c, i)
    |> Map.ofList

let private parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.concat
    |> Seq.insertAt 0 'r'

let private step (pair: char * char) =
    let w1, w2 = pair
    match waypoints[w2] - waypoints[w1] with
    | 0 -> 6
    | n when n < 0 -> n + 6
    | n when n > 0 -> n
    | _ -> 0

let private fold (input: char seq) =
    input
    |> Seq.pairwise
    |> Seq.fold (fun acc pair -> acc + step pair) 0

let private solvePart1 (input: char seq) =
    input
    |> fold

let private comparator (a: char) (b: char) =
    compare priority[a] priority[b]

let private solvePart2 (input: char seq) =
    input
    |> Seq.sortWith comparator
    |> fold

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 2
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
