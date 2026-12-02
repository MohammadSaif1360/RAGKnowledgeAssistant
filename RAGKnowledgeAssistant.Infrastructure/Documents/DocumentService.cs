using System.Text;
using UglyToad.PdfPig;

namespace RAGKnowledgeAssistant.Infrastructure.Documents;

public class DocumentService
{
    public string ExtractText(Stream pdfStream)
    {
        var extractedText = new StringBuilder();

        using var document = PdfDocument.Open(pdfStream);

        foreach (var page in document.GetPages())
            extractedText.AppendLine(page.Text);

        return extractedText.ToString();
    }
}
