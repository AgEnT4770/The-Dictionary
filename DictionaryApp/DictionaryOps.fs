module DictionaryOps

open Domain

let addWord (word: string) (def: string) (d: Dict) : Result<Dict, string> =
    let k = normalize word
    match k, def.Trim() with
    | "", _ -> Error "Please enter a word."
    | _, "" -> Error "Please enter a definition."
    | _ when d.ContainsKey k -> Error "This word already exists. Use Update instead."
    | _, v -> Ok(d.Add(k, v))

let updateWord (word: string) (def: string) (d: Dict) : Result<Dict, string> =
    let k = normalize word
    match d.ContainsKey k, def.Trim() with
    | false, _ -> Error "This word does not exist. Use Add instead."
    | _, "" -> Error "Please enter a definition."
    | true, v -> Ok(d.Add(k, v))

let deleteWord (word: string) (d: Dict) : Result<Dict, string> =
    let k = normalize word
    match d.ContainsKey k with
    | true -> Ok(d.Remove k)
    | false -> Error "This word does not exist."