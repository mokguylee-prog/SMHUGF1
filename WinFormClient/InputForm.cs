namespace WinFormClient;

public partial class InputForm : Form
{
    private System.Windows.Forms.TextBox textInput;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Button btnCancel;

    public string InputText => textInput.Text;

    public InputForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        textInput = new System.Windows.Forms.TextBox();
        btnOK = new System.Windows.Forms.Button();
        btnCancel = new System.Windows.Forms.Button();

        textInput.Location = new System.Drawing.Point(12, 12);
        textInput.Size = new System.Drawing.Size(360, 30);
        textInput.Multiline = true;
        textInput.Height = 80;

        btnOK.Location = new System.Drawing.Point(220, 100);
        btnOK.Size = new System.Drawing.Size(70, 30);
        btnOK.Text = "OK";
        btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;

        btnCancel.Location = new System.Drawing.Point(300, 100);
        btnCancel.Size = new System.Drawing.Size(70, 30);
        btnCancel.Text = "취소";
        btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

        this.ClientSize = new System.Drawing.Size(384, 140);
        this.Controls.Add(textInput);
        this.Controls.Add(btnOK);
        this.Controls.Add(btnCancel);
        this.Text = "문장 입력";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.AcceptButton = btnOK;
        this.CancelButton = btnCancel;
    }
}
