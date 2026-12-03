open System.IO

type Problem =
    | Part1
    | Part2

let day1 (part: Problem) (input: seq<string>): int =
    let sortFn = 
        match part with
        | Part1 -> Seq.sortByDescending snd
        | Part2 -> Seq.sortBy snd

    input
    |> Seq.countBy id
    |> sortFn
    |> Seq.truncate 3
    |> Seq.map (fun x -> fst x |> int)
    |> Seq.reduce (*)

[<EntryPoint>]
let main _args =
    let data = "input.txt" |> File.ReadLines
    data |> day1 Part1 |> printfn "Part 1 Solution: %d"
    data |> day1 Part2 |> printfn "Part 2 Solution: %d"
    0
