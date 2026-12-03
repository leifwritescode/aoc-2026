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

// find the vector v12 between p1 and p2
// rotate it 90 degrees to find v13
// apply v13 to p1 to find p3
// apply v12 to p3 to find p4
// returns p3 and p4 in a set for comparison
let private findFriends (p1: IntPoint2D) (p2: IntPoint2D) =
    let v12x, v12y = p2.X - p1.X, p2.Y - p1.Y
    let v13x, v13y = v12y * -1, v12x
    let p3 = IntPoint2D(p1.X + v13x, p1.Y + v13y)
    let p4 = IntPoint2D(p3.X + v12x, p3.Y + v12y)
    set[p3; p4]

let private checkSquareMathematically grid (p1: IntPoint2D) (p2: IntPoint2D) =
    findFriends p1 p2
    |> Set.isSuperset grid

// find the subset of points b where point a is to the right and either level with or south of p1
let private findAcquaintances (grid: Set<IntPoint2D>) (p1: IntPoint2D) =
    grid
    |> Seq.where (fun p2 -> p2.X > p1.X && p2.Y >= p1.Y)

// for a given p1, run the test against all of its possible neighbours.
let private countSquaresFromAcquaintances (grid: Set<IntPoint2D>) (p1: IntPoint2D) (acquaintances: IntPoint2D seq)=
    acquaintances
    |> Seq.where (fun x -> checkSquareMathematically grid p1 x)
    |> Seq.length
    
// for part 2, squares can be rotated (boo u, eric, gosh)
// for a given point A, find all points B where B.x > A.x and B.y >= A.y
// calculate distance as point D, and rotate through 90 degrees (D.x 
let private solvePart2 (input: Set<IntPoint2D>) =
    input
    |> Seq.map (fun x -> x, findAcquaintances input x)
    |> Seq.sumBy (fun (p1, a) -> countSquaresFromAcquaintances input p1 a )

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 3
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
