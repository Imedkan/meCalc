namespace Calculator;

public partial class MainPage : ContentPage
{
    private double firstValue = 0;
    private double secondValue = 0;
    private string pendingOperator = "";
    private bool startNewNumber = true;

    public MainPage()
    {
        InitializeComponent();
        Display.Text = "0";
        ExpressionLabel.Text = "";
    }

    private void OnNumberPressed(object? sender, EventArgs e)
    {
        var button = sender as Button;
        if (button == null) return;

        if (startNewNumber || Display.Text == "0")
        {
            Display.Text = button.Text;
            startNewNumber = false;
        }
        else
        {
            Display.Text = Display.Text + button.Text;
        }
    }

    private void OnOperatorPressed(object? sender, EventArgs e)
    {
        var button = sender as Button;
        if (button == null) return;

        string op = button.Text;
        double currentNumber = double.Parse(Display.Text);

        if (pendingOperator == "")
        {
            firstValue = currentNumber;
        }
        else if (!startNewNumber)
        {
            secondValue = currentNumber;
            double result = ApplyOperation(firstValue, secondValue, pendingOperator);
            firstValue = result;
            Display.Text = result.ToString();
        }

        if (op == "=")
        {
            if (pendingOperator != "")
            {
                ExpressionLabel.Text =
                    firstValue.ToString() + " " + pendingOperator + " " + secondValue.ToString() + " =";
            }
            pendingOperator = "";
            startNewNumber = true;
        }
        else
        {
            pendingOperator = op;
            ExpressionLabel.Text = firstValue.ToString() + " " + op;
            startNewNumber = true;
        }
    }

    private double ApplyOperation(double left, double right, string op)
    {
        double result = 0;

        if (op == "+") result = left + right;
        else if (op == "-") result = left - right;
        else if (op == "*") result = left * right;
        else if (op == "/") result = left / right;

        return result;
    }

    private void OnClearEntryPressed(object? sender, EventArgs e)
    {
        Display.Text = "0";
        startNewNumber = true;
    }

    private void OnClearAllPressed(object? sender, EventArgs e)
    {
        firstValue = 0;
        secondValue = 0;
        pendingOperator = "";
        startNewNumber = true;
        Display.Text = "0";
        ExpressionLabel.Text = "";
    }

    private void OnDecimalPointPressed(object? sender, EventArgs e)
    {
        if (startNewNumber)
        {
            Display.Text = "0.";
            startNewNumber = false;
        }
        else if (!Display.Text.Contains("."))
        {
            Display.Text = Display.Text + ".";
        }
    }

    private void OnSqrtPressed(object? sender, EventArgs e)
    {
        double value = double.Parse(Display.Text);

        if (value < 0)
        {
            Display.Text = "Error";
            ExpressionLabel.Text = "";
            startNewNumber = true;
            pendingOperator = "";
            return;
        }

        double result = Math.Sqrt(value);
        ExpressionLabel.Text = "√(" + value.ToString() + ")";
        Display.Text = result.ToString();

        firstValue = result;
        secondValue = 0;
        pendingOperator = "";
        startNewNumber = true;
    }

    private void OnSquarePressed(object? sender, EventArgs e)
    {
        double value = double.Parse(Display.Text);
        double result = value * value;

        ExpressionLabel.Text = value.ToString() + "²";
        Display.Text = result.ToString();

        firstValue = result;
        secondValue = 0;
        pendingOperator = "";
        startNewNumber = true;
    }
}
