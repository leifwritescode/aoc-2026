module aoc_2026_day3

open System.IO
open System.Collections.Generic
open aoc_utils
open aoc_types

let private scanLine line y =
    line
    |> Seq.indexed
    |> Seq.where (fun (_, x) -> x = '#')
    |> Seq.map (fun (i, _) -> IntPoint2D(i, y) )

let private parseInput fileName =
    File.ReadAllLines(fileName)
    |> Seq.indexed
    |> Seq.collect (fun (i, y) -> scanLine y i)
    |> HashSet

// assumes that p1 and p2 are on the grid
let private testSquare (grid: HashSet<IntPoint2D>) (p1: IntPoint2D) (p2: IntPoint2D) =
    let dx, dy = p2.X - p1.X, p2.Y - p1.Y
    let p3 = IntPoint2D(p1.X - dy, p1.Y + dx)
    let p4 = IntPoint2D(p3.X + dx, p3.Y + dy)
    grid.Contains p3 && grid.Contains p4

let private filterPart1 (p1: IntPoint2D) (p2: IntPoint2D) =
    (p1.X < p2.X) && (p1.Y = p2.Y)

let private filterPart2 (p1: IntPoint2D) (p2: IntPoint2D) =
    (p1.X < p2.X) && (p1.Y <= p2.Y)

let private squaresAtTree (grid: HashSet<IntPoint2D>) filter (p: IntPoint2D) =
    grid
    |> Seq.sumBy (fun q -> if (filter p q) && (testSquare grid p q) then 1 else 0)

let private solvePart1 (input: HashSet<IntPoint2D>) =
    input
    |> Seq.sumBy (squaresAtTree input filterPart1)

let private solvePart2 (input: HashSet<IntPoint2D>) =
    input
    |> Seq.sumBy (squaresAtTree input filterPart2)

    //|> Seq.map (fun x -> x, selectCandidateP2s input x filterPart2)
    //|> Seq.sumBy (fun (p1, p2s) -> countSquares input p1 p2s)

let main = 3 |> gasGasGas solvePart1 solvePart2 parseInput
