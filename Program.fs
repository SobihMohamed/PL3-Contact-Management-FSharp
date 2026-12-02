open System
open System.Windows.Forms
open ContactManager.UI

[<STAThread>]
[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Application.Run(MainForm.createMainForm ())
    0