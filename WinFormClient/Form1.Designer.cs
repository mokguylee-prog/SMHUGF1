namespace WinFormClient;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        // 컨트롤 선언
        var lblTitle = new System.Windows.Forms.Label();
        var lblSearchText = new System.Windows.Forms.Label();
        textSearchInput = new System.Windows.Forms.TextBox();
        btnSearch = new System.Windows.Forms.Button();

        var lblCompareList = new System.Windows.Forms.Label();
        btnAddSentence = new System.Windows.Forms.Button();
        btnRemoveSentence = new System.Windows.Forms.Button();
        listBoxSentences = new System.Windows.Forms.ListBox();

        var lblResults = new System.Windows.Forms.Label();
        dataGridResults = new System.Windows.Forms.DataGridView();

        var lblStatus = new System.Windows.Forms.Label();
        lblServerStatus = new System.Windows.Forms.Label();

        var btnStartServer = new System.Windows.Forms.Button();
        var btnStopServer = new System.Windows.Forms.Button();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
        lblTitle.Location = new System.Drawing.Point(12, 12);
        lblTitle.Text = "🔍 문장 유사도 검색 데모";

        // btnStartServer
        btnStartServer.Location = new System.Drawing.Point(650, 12);
        btnStartServer.Size = new System.Drawing.Size(60, 25);
        btnStartServer.Text = "서버시작";
        btnStartServer.Click += BtnStartServer_Click;

        // btnStopServer
        btnStopServer.Location = new System.Drawing.Point(715, 12);
        btnStopServer.Size = new System.Drawing.Size(60, 25);
        btnStopServer.Text = "서버중지";
        btnStopServer.Click += BtnStopServer_Click;

        // lblSearchText
        lblSearchText.AutoSize = true;
        lblSearchText.Location = new System.Drawing.Point(12, 45);
        lblSearchText.Text = "검색할 문장:";

        // textSearchInput
        textSearchInput.Location = new System.Drawing.Point(12, 65);
        textSearchInput.Size = new System.Drawing.Size(650, 30);
        textSearchInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        textSearchInput.Text = "This is a test";

        // btnSearch
        btnSearch.Location = new System.Drawing.Point(670, 65);
        btnSearch.Size = new System.Drawing.Size(100, 30);
        btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnSearch.Text = "검색";
        btnSearch.Click += BtnSearch_Click;

        // lblCompareList
        lblCompareList.AutoSize = true;
        lblCompareList.Location = new System.Drawing.Point(12, 105);
        lblCompareList.Text = "비교할 문장 목록:";

        // btnAddSentence
        btnAddSentence.Location = new System.Drawing.Point(12, 125);
        btnAddSentence.Size = new System.Drawing.Size(75, 25);
        btnAddSentence.Text = "+ 추가";
        btnAddSentence.Click += BtnAddSentence_Click;

        // btnRemoveSentence
        btnRemoveSentence.Location = new System.Drawing.Point(95, 125);
        btnRemoveSentence.Size = new System.Drawing.Size(75, 25);
        btnRemoveSentence.Text = "- 삭제";
        btnRemoveSentence.Click += BtnRemoveSentence_Click;

        // listBoxSentences
        listBoxSentences.Location = new System.Drawing.Point(12, 155);
        listBoxSentences.Size = new System.Drawing.Size(758, 80);
        listBoxSentences.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        listBoxSentences.Items.AddRange(new object[] {
            "This is a test sentence",
            "Hello world",
            "The weather is nice today",
            "I love programming",
            "오늘 날씨가 좋다"
        });

        // lblResults
        lblResults.AutoSize = true;
        lblResults.Location = new System.Drawing.Point(12, 245);
        lblResults.Text = "유사도 결과:";

        // dataGridResults
        dataGridResults.Location = new System.Drawing.Point(12, 265);
        dataGridResults.Size = new System.Drawing.Size(758, 180);
        dataGridResults.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
        dataGridResults.ColumnCount = 3;
        dataGridResults.Columns[0].Name = "문장";
        dataGridResults.Columns[0].Width = 200;
        dataGridResults.Columns[1].Name = "유사도";
        dataGridResults.Columns[1].Width = 80;
        dataGridResults.Columns[2].Name = "시각화";
        dataGridResults.Columns[2].Width = 450;
        dataGridResults.ReadOnly = true;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Location = new System.Drawing.Point(12, 455);
        lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        lblStatus.Text = "서버 상태:";

        // lblServerStatus
        lblServerStatus.AutoSize = true;
        lblServerStatus.Location = new System.Drawing.Point(100, 455);
        lblServerStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        lblServerStatus.Text = "⏳ 확인 중...";
        lblServerStatus.ForeColor = System.Drawing.Color.Orange;

        // Form1
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(790, 490);
        this.Controls.Add(lblTitle);
        this.Controls.Add(btnStartServer);
        this.Controls.Add(btnStopServer);
        this.Controls.Add(lblSearchText);
        this.Controls.Add(textSearchInput);
        this.Controls.Add(btnSearch);
        this.Controls.Add(lblCompareList);
        this.Controls.Add(btnAddSentence);
        this.Controls.Add(btnRemoveSentence);
        this.Controls.Add(listBoxSentences);
        this.Controls.Add(lblResults);
        this.Controls.Add(dataGridResults);
        this.Controls.Add(lblStatus);
        this.Controls.Add(lblServerStatus);
        this.Text = "문장 유사도 검색 데모";
        this.Font = new System.Drawing.Font("Arial", 10F);
    }

    private System.Windows.Forms.TextBox textSearchInput;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Button btnAddSentence;
    private System.Windows.Forms.Button btnRemoveSentence;
    private System.Windows.Forms.ListBox listBoxSentences;
    private System.Windows.Forms.DataGridView dataGridResults;
    private System.Windows.Forms.Label lblServerStatus;

    #endregion
}
