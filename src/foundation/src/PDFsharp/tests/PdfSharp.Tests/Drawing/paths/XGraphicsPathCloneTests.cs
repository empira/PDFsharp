// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PdfSharp.Drawing;
using Xunit;

namespace PdfSharp.Tests.Drawing
{
    [Collection("PDFsharp")]
    public class XGraphicsPathCloneTests
    {
        [Fact]
        public void Clone_does_not_replace_the_path_of_the_original()
        {
            var path = new XGraphicsPath();
            path.AddLine(new XPoint(50, 50), new XPoint(100, 50));
            var originalCorePath = path.Internals.CorePath;

            var clone = path.Clone();

            path.Internals.CorePath.Should().BeSameAs(originalCorePath);
            clone.Internals.CorePath.Should().NotBeSameAs(originalCorePath);
        }

        [Fact]
        public void Clone_has_same_points_as_original()
        {
            var path = new XGraphicsPath();
            path.AddLine(new XPoint(50, 50), new XPoint(100, 50));
            path.AddBezier(new XPoint(100, 50), new XPoint(110, 60), new XPoint(110, 90), new XPoint(100, 100));
            path.CloseFigure();

            var clone = path.Clone();

            clone.Internals.CorePath.PathPoints.Should().Equal(path.Internals.CorePath.PathPoints);
            clone.Internals.CorePath.PathTypes.Should().Equal(path.Internals.CorePath.PathTypes);
        }

        [Fact]
        public void Changing_the_clone_does_not_change_the_original()
        {
            var path = new XGraphicsPath();
            path.AddLine(new XPoint(50, 50), new XPoint(100, 50));
            var originalPoints = path.Internals.CorePath.PathPoints;

            var clone = path.Clone();
            clone.AddLine(new XPoint(100, 100), new XPoint(50, 100));

            path.Internals.CorePath.PathPoints.Should().Equal(originalPoints);
            clone.Internals.CorePath.PathPoints.Should().HaveCount(originalPoints.Length + 2);
        }

        [Fact]
        public void Changing_the_original_does_not_change_the_clone()
        {
            var path = new XGraphicsPath();
            path.AddLine(new XPoint(50, 50), new XPoint(100, 50));

            var clone = path.Clone();
            var clonePoints = clone.Internals.CorePath.PathPoints;
            path.AddLine(new XPoint(100, 100), new XPoint(50, 100));

            clone.Internals.CorePath.PathPoints.Should().Equal(clonePoints);
        }
    }
}
