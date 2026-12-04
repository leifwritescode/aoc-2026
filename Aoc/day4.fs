module aoc_2026_day4

open System.IO
open System.Linq
open aoc_utils

let private parseInput fileName =
    File.ReadAllLines(fileName)
    |> Seq.map _.Trim()
    |> Seq.map Seq.toArray

// get a single stride from the given barcode
let private stride o k (barcode: char array) =
    seq { for i in o .. k .. barcode.Length - 1 do yield barcode[i] }

// get a lazy sequence of all strides in the barcode
let rec private strides (k: int) (barcode: char array) =
    seq { for offset in 0 .. k - 1 do yield barcode |> stride offset k }

// oops all ?s -> true
// length = 1 -> true (this is functionally the same as oops all ?s, as that would result in a length of 1 as well)
// length = 2 and one character is a question mark -> true
// else false
let private strideIsValid (stride: char seq) =
    let distinct = stride |> Seq.distinct
    let length = distinct |> Seq.length
    match length with
    | 1 -> true
    | 2 -> stride.Contains('?')
    | _ -> false

[<TailCall>]
let rec private findSmallestK k (barcode: char array) =
    let k_periodic = barcode |> strides k |> Seq.forall strideIsValid
    if k_periodic then k
    else barcode |> findSmallestK (k + 1)

let private solvePart1 input =
    input
    |> Seq.sumBy (findSmallestK 1)

let private solvePart2 input =
    input
    |> Array.concat
    |> findSmallestK 1

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 4
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
