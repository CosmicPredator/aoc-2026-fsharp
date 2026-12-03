open System.IO

let part1 (path: string) (input: string) =
    let mutable path = path

    let mutable postion = 0
    let mutable startIndex = 0

    for c in input do
        if path[startIndex..].IndexOf(c) = 0 then
            startIndex <- startIndex + 1
            postion <- postion + 1
        
        let point = path[startIndex..].IndexOf(c)
        postion <- postion + point
        startIndex <- point + startIndex
    
    postion

let part2 (path: string) (input: string) =
    let mutable path = path

    let removeFirstChar (target: char) (str: string) =
        match str.IndexOf(target) with
        | -1 -> str // Character not found, return original string
        | idx -> str.Remove(idx, 1)
    
    let mutable input = input
    let mutable master_pointer = 0

    let findNextDistanceChar (input: string) = 
        let mutable largestDistance = 0
        let mutable largestDistanceChar = '0'
        for c in input do
            let distance = path[master_pointer+1..].IndexOf(c) + 1
            if distance > largestDistance then
                largestDistance <- distance
                largestDistanceChar <- c
        master_pointer <- master_pointer + largestDistance
        largestDistance, largestDistanceChar

    let mutable totalDistance = 0
    
    while input |> String.length <> 0 do
        let distance = input |> findNextDistanceChar
        totalDistance <- totalDistance + fst distance
        input <- removeFirstChar (snd distance) input
    
    totalDistance

[<EntryPoint>]
let main _args =
    let mutable input = "input.txt" |> File.ReadAllText
    let mutable path = "roygbv"
    
    path <- path |> String.replicate (input |> String.length)

    input |> part1 path |> printfn "Day 2 Part 1 Solution: %d"
    input |> part2 path |> printfn "Day 2 Part 2 Solution: %d"
    0
