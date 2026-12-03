module aoc_2026_day3

open System.IO
open System.Linq
open aoc_utils

let private scanLine line y =
    line
    |> Seq.indexed
    |> Seq.where (fun (_, x) -> x = '#')
    |> Seq.map (fun (i, _) -> IntPoint2D(i, y) )

let private parseInput fileName =
    File.ReadAllLines(fileName)
    |> Seq.indexed
    |> Seq.collect (fun (i, y) -> scanLine y i)
    |> Set.ofSeq

let private calculateP3P4 (p1: IntPoint2D) (p2: IntPoint2D) =
    let v12x, v12y = p2.X - p1.X, p2.Y - p1.Y
    let v13x, v13y = v12y * -1, v12x
    let p3 = IntPoint2D(p1.X + v13x, p1.Y + v13y)
    let p4 = IntPoint2D(p3.X + v12x, p3.Y + v12y)
    set[p3; p4]

let private testSquare grid (p1: IntPoint2D) (p2: IntPoint2D) =
    calculateP3P4 p1 p2
    |> Set.isSuperset grid

let private selectCandidateP2s (grid: Set<IntPoint2D>) (p1: IntPoint2D) filter=
    grid
    |> Seq.where (filter p1)

let private countSquares (grid: Set<IntPoint2D>) (p1: IntPoint2D) (acquaintances: IntPoint2D seq)=
    acquaintances
    |> Seq.where (testSquare grid p1)
    |> Seq.length

let private filterPart1 (p1: IntPoint2D) (p2: IntPoint2D) =
    (p1.X < p2.X) && (p1.Y = p2.Y)

let private filterPart2 (p1: IntPoint2D) (p2: IntPoint2D) =
    (p1.X < p2.X) && (p1.Y <= p2.Y)

let private solvePart1 (input: Set<IntPoint2D>) =
    input
    |> Seq.map (fun x -> x, selectCandidateP2s input x filterPart1)
    |> Seq.sumBy (fun (p1, p2s) -> countSquares input p1 p2s)

let private solvePart2 (input: Set<IntPoint2D>) =
    input
    |> Seq.map (fun x -> x, selectCandidateP2s input x filterPart2)
    |> Seq.sumBy (fun (p1, p2s) -> countSquares input p1 p2s)

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 3
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
