module aoc_2026_day3

open System.Drawing
open System.IO
open aoc_utils

let private scanLine (line: string, y: int) =
    line
    |> Seq.indexed
    |> Seq.where (fun (_, x) -> x = '#')
    |> Seq.map (fun (i, _) -> Point2D<int>(i, y) )

let private parseInput (fileName: string) =
    File.ReadAllLines(fileName)
    |> Seq.indexed
    |> Seq.collect (fun (i, y) -> scanLine (y, i))

let private solvePart1 (input: Point2D<int> seq) =
    0

let private solvePart2 (input: Point2D<int> seq) =
    0

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 3
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns


