module SearchEngine

open Domain

let search (query: string) (d: Dict) : (string * string) list =
    let q = normalize query
    d
    |> Map.filter (fun word _ -> word.Contains q)
    |> Map.toList
