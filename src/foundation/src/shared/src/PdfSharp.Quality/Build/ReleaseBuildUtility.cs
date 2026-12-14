// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#define TEST_DIGITS

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace PdfSharp.Quality.Build
{
    public class ReleaseBuildUtility
    {
        public ReleaseBuildUtility()
        { }

        public void AddAssembly(params Assembly[] assemblies)
        {
            foreach (var asm in assemblies)
            {
                ProcessAssembly(asm);
            }
        }

        public string[] Messages => _messages.ToArray();

        void ProcessAssembly(Assembly assembly)
        {
            var types = assembly.GetTypes();
            foreach (var type in types)
            {
                ProcessType(type);
            }
        }

        void ProcessType(Type type)
        {
            // DeclaredOnly suppresses members inherited from base classes.
            BindingFlags bf = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public |
                              BindingFlags.Static | BindingFlags.DeclaredOnly;

            if (IsMalformed(type.Name))
                AppendOutput(type.Name, $"Type {type.Name}");

            // Skip c'tors.
            //{
            //    var ctors = type.GetConstructors(bf); // TODO Check binding!
            //    foreach (var ctor in ctors)
            //    {
            //        if (IsMalformed(ctor.Name))
            //        {
            //            AppendOutput(ctor.Name, $"{type.Name}: Constructor {ctor.Name}");
            //        }
            //    }
            //}

            {
                var events = type.GetEvents(bf); // TODO Check binding!
                foreach (var @event in events)
                {
                    if (IsMalformed(@event.Name))
                    {
                        AppendOutput(@event.Name, $"{type.Name}: Event {@event.Name}");
                    }
                }
            }

            {
                var fields = type.GetFields(bf); // TODO Check binding!
                foreach (var field in fields)
                {
                    if (IsMalformed(field.Name))
                    {
                        AppendOutput(field.Name, $"{type.Name}: Field {field.Name}");
                    }
                }
            }

            {
                var methods = type.GetMethods(bf); // TODO Check binding!
                foreach (var method in methods)
                {
                    if (IsMalformed(method.Name))
                        AppendOutput(method.Name, $"{type.Name}: Method {method.Name}");
                }
            }

            {
                var properties = type.GetProperties(bf); // TODO Check binding!
                foreach (var property in properties)
                {
                    if (IsMalformed(property.Name))
                        AppendOutput(property.Name, $"{type.Name}: Property {property.Name}");
                }
            }

            {
                var types = type.GetNestedTypes(bf); // TODO Check binding!
                foreach (var nestedType in types)
                {
                    if (IsMalformed(nestedType.Name))
                        AppendOutput(nestedType.Name, $"{type.Name}: Nested type {nestedType.Name}");

                    ProcessType(nestedType);
                }
            }
            return;

            bool IsMalformed(string name)
            {
#if TEST_DIGITS
                // Ignore these names.
                if (name == "value__" ||
                    name.Contains("System.IConvertible.") ||
                    name.Contains('|') ||
                    name.Contains("USC_2") || // Used by PDFsharp/Migradoc.
                    name.Contains("USC_4") ||
                    (name.Contains('<') && name.Contains('>')) ||
                    name == "ToUInt64")
                    return false;

                var lastChar = name[^1];

                // Report trailing underscores.
                if (lastChar == '_')
                    return true;

                //// Report trailing digits. => Too many false positives.
                //if (Char.IsDigit(lastChar))
                //    return true;

                // Report trailing digits preceded by an underscore if there is only one underscore.
                if (Char.IsDigit(lastChar) && name.Length >= 2)
                {
                    var prevChar = name[^2];
                    if (prevChar == '_' && name.IndexOf('_') == name.Length - 2)
                        return true;
                }
#else
                // Ignore these names.
                if (name == "value__")
                    return false;

                var lastChar = name[^1];

                // Report trailing underscores.
                if (lastChar == '_')
                    return true;
#endif
                return false;
            }

            void AppendOutput(string fieldName, string s)
            {
                _messages.Add(s);
            }

        }
        Collection<string> _messages = new();
    }
}
