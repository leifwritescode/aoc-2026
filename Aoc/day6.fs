module aoc_2026_day6

open System.IO
open aoc_utils

let private edges (x: string) =
    let d = x.Split '-'
    let v = int d[0]
    let e = d[1].Split ',' |> Seq.map int
    (v, e)

let private normalise graph =
    graph
    |> Map.toSeq
    |> Seq.collect (fun (v, ns) ->
        ns
        |> Seq.collect (fun n -> seq { yield v, n; yield n, v }))
    |> Seq.groupBy fst
    |> Seq.map (fun (v, edges) ->
        v, edges |> Seq.map snd |> Set.ofSeq)
    |> Map.ofSeq

let private parse fileName =
    File.ReadAllLines fileName
    |> Seq.map edges
    |> Map
    |> normalise

let private epsilon vertex (graph: Map<int, int Set>) =
    let rec bfs depth visited frontier =
        let visited = frontier |> Set.union visited
        let next = frontier
                |> Seq.collect (fun x -> graph[x])
                |> Set.ofSeq
        let frontier = visited |> Set.difference next
        if frontier |> Set.isEmpty then depth
        else bfs (depth + 1) visited frontier
    bfs 1 set[] set[vertex]

let private part1 (graph: Map<int, int Set>) =
    graph
    |> Seq.map (fun v -> (v.Key, (graph |> epsilon v.Key)))
    |> Seq.minBy (fun (_, e) -> e)
    |> fst

let private manhattan origin target (graph: Map<int, int Set>) =
    let rec bfs depth visited frontier =
        let visited = frontier |> Set.union visited
        let next = frontier
                |> Seq.collect (fun x -> graph[x])
                |> Set.ofSeq
        let frontier = visited |> Set.difference next
        if frontier.Contains target then depth
        else bfs (depth + 1) visited frontier
    bfs 1 set[] set[origin]

let private onSquare (p, q, d) (u, v) =
        max (abs (u - p)) (abs (v - q)) = d

let private trilaterate d1 d2 d3 =
    let p1, q1 = 47+30, 47-30
    let p2, q2 = 29+59, 29-59
    let p3, q3 = 56+35, 56-35
    seq {
        for u in p1-d1 .. p1+d1 do
            for v in q1-d1 .. q1+d1 do
                if onSquare (p1, q1, d1) (u, v)
                   && onSquare (p2, q2, d2) (u, v)
                   && onSquare (p3, q3, d3) (u, v)
                   && (u + v) % 2 = 0 then
                    yield (u + v) / 2, (u - v) / 2
    }

let private trilaterateCorner light (graph: Map<int, int Set>) =
    let d1, d2, d3 =
        graph |> manhattan light 1,
        graph |> manhattan light 2,
        graph |> manhattan light 3
    trilaterate d1 d2 d3

let private isSquare extents corners =
    corners
    |> Seq.mapi (fun i (x1, y1) ->
        corners
        |> Seq.mapi (fun j (x2, y2) ->
            if i = j then None
            else Some (abs (x1 - x2) + abs (y1 - y2)))
        |> Seq.choose id
        |> Seq.sort
        |> Seq.toList)
    |> Seq.forall (fun ds -> ds = extents)

let private locateTarget (corners: (int * int) seq) distances =
    let minX, maxX = corners |> Seq.minBy (fun x -> x |> fst) |> fst,
                     corners |> Seq.maxBy (fun x -> x |> fst) |> fst
    let minY, maxY = corners |> Seq.minBy (fun x -> x |> snd) |> snd,
                     corners |> Seq.maxBy (fun x -> x |> snd) |> snd

    let cornerDistances =
        distances
        |> Seq.zip corners
        |> Seq.toList

    seq {
        for x in minX .. maxX do
            for y in minY .. maxY do
                if cornerDistances
                   |> Seq.forall (fun ((cx, cy), d) ->
                       abs (x - cx) + abs (y - cy) = d) then
                    yield x, y
    } |> Seq.exactlyOne

let private part2 (graph: Map<int, int Set>) =
    // we know the grid is a perfect square, and each grid position has a light
    // therefore the scale is N, such that the dimensions are NxN, where N is sqrt(num_lights)
    let scale = graph |> Seq.length |> float |> sqrt |> int

    // from there we can determine the distance between orthogonal and diagonal extents
    let distancesAtCorners = [ scale - 1; scale - 1; (scale - 1) * 2 ]

    // we know that corner lights have just two orthogonal neighbours
    let lightsOfDegree2 =
        graph
        |> Seq.where (fun k -> k.Value |> Seq.length = 2)
        |> Seq.map (fun x -> x.Key)

    // so we can find the candidate positions of those based on the three we already know
    let cornerCandidates =
        lightsOfDegree2
        |> Seq.map (fun k -> (k, graph |> trilaterateCorner k))

    // then, we need to find unique sets of four corners to test for squareness
    let combinations =
        cornerCandidates
        |> Seq.fold (fun combinations (lightId, nextCandidates) ->
            combinations
            |> Seq.collect (fun combination ->
                nextCandidates
                |> Seq.map (fun candidate ->
                    (lightId, candidate) :: combination)))
            (seq { [] })

    // and determine which of them are valid solutions, there should only be 1
    let corners =
        combinations
        |> Seq.filter (fun x ->
            x
            |> Seq.map snd
            |> isSquare distancesAtCorners)
        |> Seq.exactlyOne

    // to trilaterate with the corners, we'll need the manhattans between us and them as well
    let manhattanToDegree2Lights =
        corners
        |> Seq.map (fun x -> graph |> manhattan 2026 (x |> fst))
        |> Seq.toList

    // finally, combine the corners with the distance between them and us to find the target
    locateTarget (corners |> Seq.map snd) manhattanToDegree2Lights

let main = 6 |> gasGasGas part1 part2 parse
