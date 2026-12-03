module aoc_2026_day3

open System.IO
open System.Linq
open aoc_utils

// just reads all valid grid positions for the line, taking the line number as the y coord
let private scanLine line y =
    line
    |> Seq.indexed
    |> Seq.where (fun (_, x) -> x = '#')
    |> Seq.map (fun (i, _) -> IntPoint2D(i, y) )

// optimisation: use a set, rather than a sequence?
let private parseInput fileName =
    File.ReadAllLines(fileName)
    |> Seq.indexed
    |> Seq.collect (fun (i, y) -> scanLine y i)
    |> Set.ofSeq

// for a given position (x, y) and bound n, a square is formed by the set of coordinates
// p1(x, y); p2(x + m, y); p3(x, y + m); p4(x + m, y + m)
let private checkSquaresAt grid (p: IntPoint2D) n=
    let o = abs n - (min p.X p.Y)
    let r = seq { for i in 1 .. o do yield set[IntPoint2D(p.X + i, p.Y); IntPoint2D(p.X, p.Y + i); IntPoint2D(p.X + i, p.Y + i)] }
    r
    |> Seq.where (fun x -> x |> Set.isSuperset grid)
    |> Seq.length

let private solvePart1 (input: Set<IntPoint2D>) =
    let w = input |> Seq.maxBy _.X |> _.X
    let h = input |> Seq.maxBy _.Y |> _.Y
    let n = max w h
    input
    |> Seq.map (fun x -> checkSquaresAt input x n)
    |> Seq.sum

let private solvePart2 input =
    0

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 3
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
