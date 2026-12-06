module EntryPoint

open System
open System.Windows.Forms
open UiEvents

/// Application entry point.
/// STAThread is required because Windows Forms uses COM components
/// that must run in a Single-Threaded Apartment.
[<EntryPoint; STAThread>]
let main _ =
    // Use the modern Windows look for controls
    Application.EnableVisualStyles()
    // Build the main form (from UiEvents) and start the message loop
    Application.Run(buildForm ())
    // Exit code 0 = success
    0