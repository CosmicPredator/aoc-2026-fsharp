open System.IO
open System.Collections.Generic

let part1 (input: array<string>) =
    let cols = input[0].Length
    let rows = input.Length
    let mutable sc = 0

    for i, row in Array.indexed input do
        let mutable cci = 0

        while cci < cols - 1 do
            if row[cci] = '#' then
                let mutable aci = cci + 1

                while aci < rows do
                    if row[aci] = '#' then
                        let dist = aci - cci

                        if i + dist < cols && input[i + dist][cci] = '#' && input[i + dist][aci] = '#' then
                            sc <- sc + 1

                    aci <- aci + 1

            cci <- cci + 1

    sc

let part2 (input: array<string>) =
    let cols = input[0].Length
    let rows = input.Length
    let mutable sc = 0

    for ay in 0 .. rows - 1 do
        for ax in 0 .. cols - 1 do
            if input[ay][ax] = '#' then
                for by in 0 .. rows - 1 do
                    for bx in 0 .. cols - 1 do
                        if input[by][bx] = '#' && (ax <> bx || ay <> by) then
                            let dx = bx - ax
                            let dy = by - ay

                            let cx = bx - dy
                            let cy = by + dx
                            let ex = ax - dy
                            let ey = ay + dx

                            if
                                cx >= 0
                                && cx < cols
                                && cy >= 0
                                && cy < rows
                                && ex >= 0
                                && ex < cols
                                && ey >= 0
                                && ey < rows
                            then
                                if input[cy][cx] = '#' && input[ey][ex] = '#' then
                                    sc <- sc + 1

    sc / 4

[<EntryPoint>]
let main _args =
    let input = "input.txt" |> File.ReadAllLines

    input |> part1 |> printfn "Day 3 Part 1 Solution: %d"
    input |> part2 |> printfn "Day 3 Part 2 Solution: %d"
    0
