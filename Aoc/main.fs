let choose day =
    match day with
    | 1 -> aoc_2026_day1.main
    | _ -> printfn "Bit early for that..."

[<EntryPoint>]
let main argv =
    match argv with
    | [| day |] ->
        int day |> choose
        0
    | _ ->
        printfn "Usage: dotnet run <integer>"
        1
