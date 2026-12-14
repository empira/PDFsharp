// MigraDoc - Creating Documents on the Fly
// See the LICENSE file in the solution root for more information.

using System.Collections;

namespace MigraDoc.Tests.DDL
{
    /*
    "!Index.mdddl"
    "Attributes-Border.mdddl"
    "Attributes-Color.mdddl"
    "Attributes-LineAndFillFormat.mdddl"
    "Attributes-Shading.mdddl"
    "Attributes-Units.mdddl"
    "Barcode.mdddl"
    "Chart-Layout.mdddl"
    "Chart-Types.mdddl"
    "Document-Info.mdddl"
    "Document-Style.mdddl"
    "Document-Styles.mdddl"
    "Image-Layout.mdddl"
    "Paragraph-Fields.mdddl"
    "Paragraph-Font.mdddl"
    "Paragraph-Footnotes.mdddl"
    "Paragraph-Hyperlinks.mdddl"
    "Paragraph-Hyphenation.mdddl"
    "Paragraph-Layout.mdddl"
    "Paragraph-OutlineLevel.mdddl"
    "Paragraph-PagebreakControl.mdddl"
    "Paragraph-Spaces.mdddl"
    "Paragraph-SpecialCharacters.mdddl"
    "Paragraph-Tabs.mdddl"
    "Section-HeaderAndFooter.mdddl"
    "Section-HorizontalPagebreak.mdddl"
    "Section-MirrorMargins.mdddl"
    "Section-PageLayout.mdddl"
    "Section-PageNumbering.mdddl"
    "Shape-Layout.mdddl"
    "SquareWithColorGradient.png"
    "Table-CellLayout.mdddl"
    "Table-Inheritance.mdddl"
    "Table-Layout.mdddl"
    "TextFrame-Layout.mdddl"
    */

    class GbeFiles : IEnumerable<string>
    {
        public const string Index = "!Index.mdddl";
        public const string AttributesBorder = "Attributes-Border.mdddl";
        public const string AttributesColor = "Attributes-Color.mdddl";
        public const string AttributesLineAndFillFormat = "Attributes-LineAndFillFormat.mdddl";
        public const string AttributesShading = "Attributes-Shading.mdddl";
        public const string AttributesUnits = "Attributes-Units.mdddl";
        public const string Barcode = "Barcode.mdddl";
        public const string ChartLayout = "Chart-Layout.mdddl";
        public const string ChartTypes = "Chart-Types.mdddl";
        public const string DocumentInfo = "Document-Info.mdddl";
        public const string DocumentStyle = "Document-Style.mdddl";
        public const string DocumentStyles = "Document-Styles.mdddl";
        public const string ImageLayout = "Image-Layout.mdddl";
        public const string ParagraphFields = "Paragraph-Fields.mdddl";
        public const string ParagraphFont = "Paragraph-Font.mdddl";
        public const string ParagraphFootnotes = "Paragraph-Footnotes.mdddl";
        public const string ParagraphHyperlinks = "Paragraph-Hyperlinks.mdddl";
        public const string ParagraphHyphenation = "Paragraph-Hyphenation.mdddl";
        public const string ParagraphLayout = "Paragraph-Layout.mdddl";
        public const string ParagraphOutlineLevel = "Paragraph-OutlineLevel.mdddl";
        public const string ParagraphPagebreakControl = "Paragraph-PagebreakControl.mdddl";
        public const string ParagraphSpaces = "Paragraph-Spaces.mdddl";
        public const string ParagraphSpecialCharacters = "Paragraph-SpecialCharacters.mdddl";
        public const string ParagraphTabs = "Paragraph-Tabs.mdddl";
        public const string SectionHeaderAndFooter = "Section-HeaderAndFooter.mdddl";
        public const string SectionHorizontalPagebreak = "Section-HorizontalPagebreak.mdddl";
        public const string SectionMirrorMargins = "Section-MirrorMargins.mdddl";
        public const string SectionPageLayout = "Section-PageLayout.mdddl";
        public const string SectionPageNumbering = "Section-PageNumbering.mdddl";
        public const string ShapeLayout = "Shape-Layout.mdddl";
        public const string TableCellLayout = "Table-CellLayout.mdddl";
        public const string TableInheritance = "Table-Inheritance.mdddl";
        public const string TableLayout = "Table-Layout.mdddl";
        public const string TextFrameLayout = "TextFrame-Layout.mdddl";

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public IEnumerator<string> GetEnumerator()
        {
            yield return Index;
            yield return AttributesBorder;
            yield return AttributesColor;
            yield return AttributesLineAndFillFormat;
            yield return AttributesShading;
            yield return AttributesUnits;
            yield return Barcode;
            yield return ChartLayout;
            yield return ChartTypes;
            yield return DocumentInfo;
            yield return DocumentStyle;
            yield return DocumentStyles;
            yield return ImageLayout;
            yield return ParagraphFields;
            yield return ParagraphFont;
            yield return ParagraphFootnotes;
            yield return ParagraphHyperlinks;
            yield return ParagraphHyphenation;
            yield return ParagraphLayout;
            yield return ParagraphOutlineLevel;
            yield return ParagraphPagebreakControl;
            yield return ParagraphSpaces;
            yield return ParagraphSpecialCharacters;
            yield return ParagraphTabs;
            yield return SectionHeaderAndFooter;
            yield return SectionHorizontalPagebreak;
            yield return SectionMirrorMargins;  
            yield return SectionPageLayout;    
            yield return SectionPageNumbering;
            yield return ShapeLayout;
            yield return TableCellLayout;
            yield return TableInheritance;
            yield return TableLayout;
            yield return TextFrameLayout;
        }
    }
}
