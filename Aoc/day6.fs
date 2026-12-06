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

let private epsilon (graph: Map<int, int Set>) vertex =
    let rec bfs depth visited frontier =
        let visited = frontier |> Set.union visited
        let next = frontier
                |> Seq.collect (fun x -> graph[x])
                |> Set.ofSeq
        let frontier = visited |> Set.difference next
        if frontier |> Set.isEmpty then depth
        else bfs (depth + 1) visited frontier
    bfs 0 set[] set[vertex]

let private part1 (graph: Map<int, int Set>) =
    graph
    |> Seq.map (fun v -> (v.Key, (v.Key |> epsilon graph)))
    |> Seq.minBy (fun (_, e) -> e)
    |> _.Item1

let private part2 (graph: Map<int, int Set>) = 0

let main = 6 |> gasGasGas part1 part2 parse
