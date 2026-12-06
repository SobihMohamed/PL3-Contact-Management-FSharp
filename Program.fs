open System
open System.Windows.Forms
open ContactManager.UI.MainForm

[<STAThread>]
[<EntryPoint>]
let main _ =

    Application.EnableVisualStyles()

    Application.SetCompatibleTextRenderingDefault(false)

    Application.Run(createMainForm (fun _ -> None))

    0