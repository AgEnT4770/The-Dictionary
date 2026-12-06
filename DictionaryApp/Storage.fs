module Storage

open System
open System.IO
open System.Collections.Generic
open System.Text.Json
open Domain

let filePath = Path.Combine(AppContext.BaseDirectory, "dictionary.json")

let saveToFile (path: string) (d: Dict) =
    let dic = Dictionary<string, string>()
    d |> Map.iter (fun k v -> dic.[k] <- v)
    let options = JsonSerializerOptions(WriteIndented = true)
    File.WriteAllText(path, JsonSerializer.Serialize(dic, options))

let loadFromFile (path: string) : Dict =
    File.ReadAllText path
    |> JsonSerializer.Deserialize<Dictionary<string, string>>
    |> Seq.map (fun kv -> kv.Key, kv.Value)
    |> Map.ofSeq
