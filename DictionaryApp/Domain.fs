module Domain

type Dict = Map<string, string>

let normalize (w: string) = w.Trim().ToLowerInvariant()