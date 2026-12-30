// Composes the approved Laboratory sidebar, stage list, information cards and map empty state.
// Retains Evolve's blue palette and bitmap font; only completed published data is presented as a map.
using Evolve.Engine.WorldGeneration;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace Evolve.Game;

internal static class LaboratoryPresentation
{
    public static readonly Color4 Background = new(0.075f, 0.09f, 0.10f, 1);

    public static void Draw(PixelMenuRenderer renderer, LaboratorySession session,
        LaboratoryLayout layout, int width, int height, LaboratoryUiState ui)
    {
        DrawMapFrame(renderer, session, layout, width, height);
        DrawSidebar(renderer, session, layout, width, height, ui);
        DrawNavigation(renderer, layout, width, height);
    }

    // Map guidance and legends stay below the sidebar, in the original first rendering batch.
    private static void DrawMapFrame(PixelMenuRenderer renderer, LaboratorySession session,
        LaboratoryLayout layout, int width, int height)
    {
        var view = layout.Viewport;
        renderer.Begin(width, height);
        renderer.Border((float)view.X, (float)view.Y, (float)view.Width, (float)view.Height, 1, MainMenuStyle.Border);
        if (session.Grid is null)
        {
            double center = view.X + view.Width / 2;
            Line(renderer, "MAPA", center, view.Y + view.Height / 2 - 28 * layout.Scale, view.Width - 16, 2 * layout.Scale);
            string prompt = "CREE UNA SESION Y EJECUTE GRID";
            Lines(renderer, prompt, new(view.X + 8, view.Y + view.Height / 2, view.Width - 16, 50 * layout.Scale), layout.Scale, true);
        }
        else
        {
            string hint = "RUEDA: ZOOM | DERECHO: MOVER | F: AJUSTAR";
            if (!session.ShowingContinentalBase && !session.ShowingRelief && session.SelectedView == GenerationStage.Tectonics)
            {
                hint += $" | B: LIMITES {(session.ShowBoundaries ? "SI" : "NO")}";
                if (session.TectonicView is TectonicView.Plates or TectonicView.Motion or TectonicView.MantleFlow)
                    hint += $" | V: FLECHAS {(session.ShowMotion ? "SI" : "NO")}";
            }
            Lines(renderer, hint, new(view.X + 8, view.Y + view.Height - 42 * layout.Scale, view.Width - 16, 40 * layout.Scale), layout.Scale, true);
            if (!session.ShowingContinentalBase && !session.ShowingRelief && session.SelectedView == GenerationStage.Tectonics && session.Display is not null)
                Legend(renderer, session, layout);
            if (!session.ShowingContinentalBase && !session.ShowingRelief && session.SelectedView == GenerationStage.Landmasses && session.Landmass is not null)
            {
                string legend = session.LandmassView switch
                {
                    LandmassView.Components => "COLORES POR MASA TERRESTRE | AZUL: OCEANO",
                    LandmassView.Coasts => "AMARILLO: COSTA (TIERRA Y OCEANO)",
                    _ => "VERDE: TIERRA | AZUL: OCEANO"
                };
                Lines(renderer, legend, new(view.X + 8, view.Y + 8, view.Width - 16, 42 * layout.Scale), layout.Scale, true);
            }
        }
        if (session.ShowingRelief)
        {
            Card(renderer, new(view.X + 8, view.Y + 8, Math.Min(570 * layout.Scale, view.Width - 16), 92 * layout.Scale));
            Lines(renderer, (session.ReliefView == TectonicReliefView.ExceptionalMountains
                    ? TectonicReliefDisplay.Name(session.ReliefView) : "BALANCED") + "\n" + TectonicReliefDisplay.Legend(session.ReliefView),
                new(view.X + 12, view.Y + 12, view.Width - 24, 80 * layout.Scale), layout.Scale);
            double barWidth = Math.Min(540 * layout.Scale, view.Width - 32);
            // Mountain categories use swatches; the other views sample their fixed mesh transfer functions.
            for (int index = 0; index < 32; index++)
            {
                double fraction = index / 31d;
                var color = session.ReliefView == TectonicReliefView.ExceptionalMountains
                    ? index < 10 ? new System.Numerics.Vector3(.25f,.3f,.3f) : index < 21 ? new System.Numerics.Vector3(1f,.8f,.15f) : new System.Numerics.Vector3(1f,.15f,.8f)
                    : session.ReliefView == TectonicReliefView.CoastalTransition
                    ? TectonicReliefDisplay.Signed((fraction - 1) * 60, 60)
                    : TectonicReliefDisplay.UsesTerrain(session.ReliefView) && session.ReliefView != TectonicReliefView.Elevation
                    ? TectonicReliefDisplay.Signed(session.ReliefView==TectonicReliefView.TerrainAdaptation?fraction:(2*fraction-1)*TectonicReliefDisplay.Limit(session.ReliefView),TectonicReliefDisplay.Limit(session.ReliefView))
                    : session.ReliefView == TectonicReliefView.Relief
                    ? TectonicReliefDisplay.Signed((2 * fraction - 1) * 60, 60)
                    : session.ReliefView is TectonicReliefView.MantleAdjustment or TectonicReliefView.MantleAlignment
                        ? TectonicReliefDisplay.Signed(2 * fraction - 1, 1) : TectonicReliefDisplay.HeightColor(1 + 98 * fraction);
                renderer.Rectangle((float)(view.X + 16 + index * barWidth / 32), (float)(view.Y + 77 * layout.Scale),
                    (float)(barWidth / 32 + .25), (float)(8 * layout.Scale), new(color.X, color.Y, color.Z, 1));
            }
        }
        if (session.ShowingContinentalBase)
        {
            Card(renderer, new(view.X + 8, view.Y + 8, Math.Min(440 * layout.Scale, view.Width - 16), 75 * layout.Scale));
            Lines(renderer, session.BaseLegend,
                new(view.X + 12, view.Y + 12, view.Width - 24, 68 * layout.Scale), layout.Scale);
            // The selected productive base keeps its fixed 1-40 scale, independent of world extrema.
            double barWidth = Math.Min(420 * layout.Scale, view.Width - 32);
            for (int index = 0; index < 32; index++)
            {
                var color = ContinentalBaseDisplay.BaseColor(1 + 39 * index / 31d);
                renderer.Rectangle((float)(view.X + 16 + index * barWidth / 32), (float)(view.Y + 65 * layout.Scale),
                    (float)(barWidth / 32 + .25), (float)(8 * layout.Scale), new(color.X, color.Y, color.Z, 1));
            }
        }
        renderer.Rectangle(0, 0, (float)layout.SidebarWidth, height, MainMenuStyle.Background);
        renderer.End();
    }

    // All scrolling content shares one scissor region and one batch; popups remain its final elements.
    private static void DrawSidebar(PixelMenuRenderer renderer, LaboratorySession session,
        LaboratoryLayout layout, int width, int height, LaboratoryUiState ui)
    {
        var clip = layout.SidebarClip;
        GL.Enable(EnableCap.ScissorTest);
        try
        {
            GL.Scissor((int)clip.X, (int)(height - clip.Y - clip.Height), (int)clip.Width, (int)clip.Height);
            renderer.Begin(width, height);
            DrawConfiguration(renderer, session, layout, ui);
            DrawStageProgress(renderer, session, layout);
            DrawSelectionInformation(renderer, session, layout, ui);
            DrawLandmassStatistics(renderer, session, layout);
            DrawDropdown(renderer, session, layout, ui);
            renderer.End();
        }
        finally { GL.Disable(EnableCap.ScissorTest); }
    }

    // Configuration labels and controls retain their original order and geometry.
    private static void DrawConfiguration(PixelMenuRenderer renderer, LaboratorySession session,
        LaboratoryLayout layout, LaboratoryUiState ui)
    {
        Label(renderer, "GENERACION DE MUNDO", layout.Card(0, 18), 2 * layout.Scale);
        Label(renderer, "LABORATORIO", layout.Card(20, 12), layout.Scale);
        Label(renderer, "TIPO DE MAPA", layout.Card(40, 10), layout.Scale);
        Label(renderer, "TAMANO", layout.Card(90, 10), layout.Scale);
        Label(renderer, "SEMILLA", layout.Card(140, 10), layout.Scale);
        Label(renderer, "VISTA", layout.Card(190, 10), layout.Scale);
        foreach (var action in LaboratoryLayout.Controls.Where(action => action != LaboratoryAction.Back))
        {
            string label = action switch
            {
                LaboratoryAction.Size => session.Size.ToString(),
                LaboratoryAction.WorldType => session.WorldType.ToString(),
                LaboratoryAction.Seed => session.SeedText + (ui.EditingSeed ? "_" : ""),
                LaboratoryAction.Randomize => "R",
                LaboratoryAction.View => session.ViewName,
                LaboratoryAction.Fit => "AJUSTAR",
                LaboratoryAction.Create => "CREAR SESION",
                _ => "CONFIGURACION"
            };
            Card(renderer, layout.Control(action), action == LaboratoryAction.Seed && ui.EditingSeed);
            Label(renderer, label, layout.Control(action), Math.Min(2, layout.Scale));
            if (action is LaboratoryAction.Size or LaboratoryAction.WorldType or LaboratoryAction.View)
            {
                var field = layout.Control(action);
                for (int row = 0; row < 3; row++)
                {
                    double x = field.X + field.Width - (12 - row) * layout.Scale;
                    renderer.Rectangle((float)x, (float)(field.Y + (10 + row) * layout.Scale),
                        (float)layout.Scale, (float)layout.Scale, MainMenuStyle.Text);
                    renderer.Rectangle((float)(x + (4 - 2 * row) * layout.Scale), (float)(field.Y + (10 + row) * layout.Scale),
                        (float)layout.Scale, (float)layout.Scale, MainMenuStyle.Text);
                }
            }
        }
    }

    // Progress and notices are projected from the same session without executing generation.
    private static void DrawStageProgress(PixelMenuRenderer renderer, LaboratorySession session, LaboratoryLayout layout)
    {
        Card(renderer, layout.Card(312, 44));
        Lines(renderer, session.Notice, layout.Card(314, 40), layout.Scale);
        Label(renderer, "GENERACION MANUAL",
            layout.Card(366, 10), layout.Scale);
        foreach (var stage in Enum.GetValues<GenerationStage>())
        {
            var bounds = layout.Stage(stage);
            bool enabled = session.IsCompleted(stage) ||
                (session.Context?.GetProgress().NextStage == stage && session.CanAdvance);
            Card(renderer, bounds, session.SelectedView == stage, enabled);
            Label(renderer, $"{(int)stage:00} - {stage}", new(bounds.X + 4, bounds.Y + 2, bounds.Width - 8, 9 * layout.Scale), layout.Scale);
            Label(renderer, session.StageStatus(stage), new(bounds.X + 4, bounds.Y + 12 * layout.Scale, bounds.Width - 8, 9 * layout.Scale), layout.Scale,
                enabled ? MainMenuStyle.Text : MainMenuStyle.VersionText);
        }
    }

    // Final Elevation has a readable summary; other views retain their original inspection text.
    private static void DrawSelectionInformation(PixelMenuRenderer renderer, LaboratorySession session, LaboratoryLayout layout, LaboratoryUiState ui)
    {
        Card(renderer, layout.Card(LaboratoryLayout.InformationY, layout.InformationHeight));
        if (ui.InspectElevation(session) is { } inspection)
        {
            DrawElevationInspection(renderer, inspection, layout, ui);
            return;
        }
        Label(renderer, "INFORMACION DE CELDA", layout.Card(LaboratoryLayout.InformationY + 4, 12), layout.Scale);
        Lines(renderer, session.DescribeSelection(), layout.Card(LaboratoryLayout.InformationY + 22, layout.InformationHeight - 28), layout.Scale);
    }

    // Contribution rows are individually rounded for display; the highlighted height is the published byte.
    private static void DrawElevationInspection(PixelMenuRenderer renderer, ElevationCellInspection inspection,
        LaboratoryLayout layout, LaboratoryUiState ui)
    {
        double top = LaboratoryLayout.InformationY, width = layout.SidebarClip.Width / layout.Scale;
        Label(renderer, "ALTURA FINAL", layout.Card(top + 6, 20), layout.Scale, MainMenuStyle.HighlightedBorder);
        Label(renderer, inspection.HeightText, layout.At(6, top + 30, 88, 34), 2 * layout.Scale);
        RightValue(renderer, inspection.ConceptualMeters, layout.At(98, top + 30, width - 110, 24), layout.Scale);
        Label(renderer, "METROS CONCEPTUALES", layout.At(98, top + 56, width - 110, 12), layout.Scale, MainMenuStyle.VersionText);
        Label(renderer, "1 UNIDAD: 40 M CONCEPTUALES", layout.Card(top + 68, 10), layout.Scale, MainMenuStyle.VersionText);
        Label(renderer, "ALTURA PREVIA: " + inspection.PreviousHeightText, layout.Card(top + 80, 12), layout.Scale);
        var divider = layout.At(8, top + 96, width - 16, 1);
        renderer.Rectangle((float)divider.X, (float)divider.Y, (float)divider.Width, (float)divider.Height, MainMenuStyle.Border);
        Label(renderer, "COMPOSICION DE ALTURA", layout.Card(top + 104, 22), layout.Scale);
        DrawInspectionRows(renderer, inspection.Composition, layout, 132, 48);
        Label(renderer, "INFORMACION GENERAL", layout.Card(top + 378, 22), layout.Scale);
        DrawInspectionRows(renderer, inspection.General, layout, 404, Math.Min(100, (width - 24) * .45));
        var control = layout.Control(LaboratoryAction.TechnicalDetails);
        Card(renderer, control, ui.TechnicalDetailsExpanded);
        Label(renderer, ui.TechnicalDetailsExpanded ? "- DATOS TECNICOS" : "+ DATOS TECNICOS", control, layout.Scale);
        if (!ui.TechnicalDetailsExpanded) return;
        var lines = inspection.TechnicalLines(ElevationCellInspection.TechnicalColumns(width));
        for (int index = 0; index < lines.Count; index++)
            Label(renderer, lines[index], layout.At(6, top + ElevationCellInspection.CollapsedHeight +
                index * ElevationCellInspection.TechnicalLineHeight, width - 18, ElevationCellInspection.TechnicalLineHeight), layout.Scale);
    }

    private static void DrawInspectionRows(PixelMenuRenderer renderer, IReadOnlyList<ElevationCellInspection.Item> items,
        LaboratoryLayout layout, double y, double valueWidth)
    {
        double nameWidth = layout.SidebarClip.Width / layout.Scale - 28 - valueWidth;
        foreach (var item in items)
        {
            double top = LaboratoryLayout.InformationY + y;
            Label(renderer, item.Name, layout.At(6, top + 2, nameWidth, item.Continuation.Length == 0 ? item.Height - 4 : 16), layout.Scale);
            if (item.Continuation.Length != 0)
                Label(renderer, item.Continuation, layout.At(6, top + 20, nameWidth, 16), layout.Scale);
            RightValue(renderer, item.Value, layout.At(16 + nameWidth, top, valueWidth, item.Unit.Length == 0 ? item.Height : 24), layout.Scale);
            if (item.Unit.Length != 0)
                RightValue(renderer, item.Unit, layout.At(16 + nameWidth, top + 26, valueWidth, 10), layout.Scale, MainMenuStyle.VersionText);
            y += item.Height;
        }
    }

    private static void RightValue(PixelMenuRenderer renderer, string text, LaboratoryBounds bounds, double pixel, Color4? color = null)
    {
        double actual = Math.Min(pixel, Math.Max(1, Math.Floor(bounds.Width / Math.Max(1, text.Length * LegacyBitmapFont.Advance))));
        double textWidth = (text.Length * LegacyBitmapFont.Advance - 1) * actual;
        renderer.CenteredText(text, (float)(bounds.X + bounds.Width - textWidth / 2),
            (float)(bounds.Y + (bounds.Height - LegacyBitmapFont.Height * actual) / 2), (float)actual, color ?? MainMenuStyle.Text);
    }

    // Dropdown options draw after the underlying cards inside the same sidebar clip.
    private static void DrawDropdown(PixelMenuRenderer renderer, LaboratorySession session,
        LaboratoryLayout layout, LaboratoryUiState ui)
    {
        if (ui.Dropdown is { } popup)
        {
            string[] options = popup switch
            {
                LaboratoryAction.Size => Enum.GetNames<MapSize>(),
                LaboratoryAction.WorldType => Enum.GetNames<WorldType>(),
                _ => Enumerable.Range(0, LaboratorySession.ViewOptionCount).Select(LaboratorySession.ViewOptionName).ToArray()
            };
            for (int index = ui.FirstOption; index < Math.Min(options.Length, ui.FirstOption + layout.VisibleOptions(options.Length)); index++)
            {
                var bounds = layout.DropdownOption(popup, index, options.Length, ui.FirstOption);
                Card(renderer, bounds, ui.HighlightedOption == index);
                Label(renderer, options[index], bounds, layout.Scale,
                    popup == LaboratoryAction.View && !session.CanSelectViewOption(index) ? MainMenuStyle.VersionText : MainMenuStyle.Text);
            }
        }
    }

    // Statistics are a read-only projection in the existing scrolling column, shown only for a valid publication.
    private static void DrawLandmassStatistics(PixelMenuRenderer renderer, LaboratorySession session, LaboratoryLayout layout)
    {
        if (session.Landmass is not { } data || layout.StatisticsHeight == 0) return;
        Card(renderer, layout.Card(layout.StatisticsY, layout.StatisticsHeight));
        Label(renderer, "COBERTURA DEL MUNDO", layout.Card(layout.StatisticsY + 4, 12), layout.Scale);
        var bar = layout.At(4, layout.StatisticsY + 22, layout.SidebarClip.Width / layout.Scale - 8, 12);
        float landWidth = (float)(bar.Width * LandmassVisualGeometry.LandFraction(data));
        var land = LandmassVisualGeometry.Land; var ocean = LandmassVisualGeometry.Ocean;
        renderer.Rectangle((float)bar.X, (float)bar.Y, (float)bar.Width, (float)bar.Height, new Color4(ocean.X, ocean.Y, ocean.Z, 1));
        renderer.Rectangle((float)bar.X, (float)bar.Y, landWidth, (float)bar.Height, new Color4(land.X, land.Y, land.Z, 1));
        Lines(renderer, LandmassVisualGeometry.Statistics(data), layout.Card(layout.StatisticsY + 40, layout.StatisticsHeight - 44), layout.Scale);
    }

    // Pinned navigation and the scrollbar remain the final batch, outside the sidebar clip.
    private static void DrawNavigation(PixelMenuRenderer renderer, LaboratoryLayout layout, int width, int height)
    {
        var clip = layout.SidebarClip;
        renderer.Begin(width, height);
        Card(renderer, layout.Control(LaboratoryAction.Back));
        Label(renderer, "< SALIR AL MENU", layout.Control(LaboratoryAction.Back), layout.Scale);
        if (layout.MaximumScroll > 0)
        {
            double track = clip.Height;
            double thumb = Math.Max(18 * layout.Scale, track * track / (track + layout.MaximumScroll));
            double y = clip.Y + (track - thumb) * layout.Scroll / layout.MaximumScroll;
            renderer.Rectangle((float)(layout.SidebarWidth - 5 * layout.Scale), (float)y, (float)(2 * layout.Scale), (float)thumb, MainMenuStyle.Border);
        }
        renderer.End();
    }

    private static void Legend(PixelMenuRenderer renderer, LaboratorySession session, LaboratoryLayout layout)
    {
        var viewport = layout.Viewport; double pixel = layout.Scale;
        double width = Math.Max(1, Math.Min(330 * pixel, viewport.Width - 12 * pixel));
        double height = Math.Max(1, Math.Min(118 * pixel, viewport.Height - 40 * pixel));
        var bounds = new LaboratoryBounds(viewport.X + 6 * pixel, viewport.Y + 6 * pixel, width, height);
        Card(renderer, bounds);
        Label(renderer, session.ViewName, new(bounds.X, bounds.Y + 3 * pixel, width, 12 * pixel), pixel);
        var mode = session.TectonicView; var display = session.Display!;
        var scale = display.Scale(mode);
        Label(renderer, scale.Unit, new(bounds.X, bounds.Y + 17 * pixel, width, 10 * pixel), pixel, MainMenuStyle.VersionText);
        if (mode == TectonicView.Plates)
        {
            double swatch = (width - 12 * pixel) / 7;
            for (byte plate = 0; plate < 14; plate++)
            {
                var color = TectonicVisualGeometry.Color(plate);
                var cell = new LaboratoryBounds(bounds.X + 6 * pixel + plate % 7 * swatch, bounds.Y + (34 + plate / 7 * 18) * pixel, swatch - pixel, 16 * pixel);
                renderer.Rectangle((float)cell.X, (float)cell.Y, (float)cell.Width, (float)cell.Height, new(color.X, color.Y, color.Z, 1));
                Label(renderer, plate.ToString("00"), cell, pixel, new Color4(.06f,.09f,.12f,1), true);
            }
            Lines(renderer, "14 TERRITORIOS REALES\nB: LIMITES | V: MOVIMIENTO", new(bounds.X, bounds.Y + 76 * pixel, width, 36 * pixel), pixel);
            return;
        }
        for (int index = 0; index < 48; index++)
        {
            var color = display.ColorAt(mode, scale.Minimum + (scale.Maximum - scale.Minimum) * index / 47d);
            renderer.Rectangle((float)(bounds.X + 6 * pixel + index * (width - 12 * pixel) / 48), (float)(bounds.Y + 34 * pixel),
                (float)((width - 12 * pixel) / 48 + .25), (float)(9 * pixel), new(color.X, color.Y, color.Z, 1));
        }
        Label(renderer, TectonicDisplay.Format(scale.Minimum), new(bounds.X, bounds.Y + 46 * pixel, width / 2, 10 * pixel), pixel);
        Label(renderer, TectonicDisplay.Format(scale.Maximum), new(bounds.X + width / 2, bounds.Y + 46 * pixel, width / 2, 10 * pixel), pixel);
        string note = mode switch
        {
            TectonicView.Motion => "FLECHAS: DIRECCION Y VELOCIDAD\nLONGITUD PROPORCIONAL; V: MOSTRAR",
            TectonicView.MantleFlow => "FLECHAS: MUESTRA DE CELDAS REALES\nLONGITUD PROPORCIONAL A MAGNITUD\nX: ESTE | Y: SUR | V: MOSTRAR",
            TectonicView.VerticalMotion => "- DESCENSO | 0 NEUTRO | + ASCENSO\nINDICADOR DISCRETO, NO VELOCIDAD",
            TectonicView.MantlePotential => "NEGATIVO / CERO / POSITIVO\nESCALA SIMETRICA DEL RESULTADO",
            _ => "CERO A MAXIMO DEL RESULTADO\nDIAGNOSTICO CINEMATICO, NO PRESION"
        };
        Lines(renderer, note, new(bounds.X, bounds.Y + 63 * pixel, width, Math.Max(1, height - 66 * pixel)), pixel);
    }

    private static void Card(PixelMenuRenderer renderer, LaboratoryBounds bounds, bool selected = false, bool enabled = true)
    {
        renderer.Rectangle((float)bounds.X + 2, (float)bounds.Y + 2, (float)bounds.Width, (float)bounds.Height, MainMenuStyle.Shadow);
        renderer.Rectangle((float)bounds.X, (float)bounds.Y, (float)bounds.Width, (float)bounds.Height, enabled ? MainMenuStyle.Button : Background);
        renderer.Border((float)bounds.X, (float)bounds.Y, (float)bounds.Width, (float)bounds.Height, 1,
            selected ? MainMenuStyle.HighlightedBorder : MainMenuStyle.Border);
    }

    private static void Label(PixelMenuRenderer renderer, string text, LaboratoryBounds bounds, double pixel, Color4? color = null, bool centered = false)
    {
        double actual = Math.Min(pixel, Math.Max(1, Math.Floor((bounds.Width - 8) / Math.Max(1, text.Length * LegacyBitmapFont.Advance))));
        double center = centered ? bounds.X + bounds.Width / 2 : bounds.X + 6 + (text.Length * LegacyBitmapFont.Advance - 1) * actual / 2;
        renderer.CenteredText(text, (float)center,
            (float)(bounds.Y + (bounds.Height - LegacyBitmapFont.Height * actual) / 2), (float)actual, color ?? MainMenuStyle.Text);
    }

    private static void Line(PixelMenuRenderer renderer, string text, double center, double top, double width, double pixel) =>
        Label(renderer, text, new(center - width / 2, top, width, 16 * pixel), pixel, centered: true);

    private static void Lines(PixelMenuRenderer renderer, string text, LaboratoryBounds bounds, double pixel, bool centered = false)
    {
        int columns = Math.Max(1, (int)((bounds.Width - 12) / (LegacyBitmapFont.Advance * pixel)));
        int row = 0;
        foreach (var paragraph in text.Split('\n'))
        {
            for (int start = 0; start < paragraph.Length && (row + 1) * 10 * pixel <= bounds.Height; start += columns)
            {
                string part = paragraph.Substring(start, Math.Min(columns, paragraph.Length - start));
                double center = centered ? bounds.X + bounds.Width / 2 : bounds.X + 6 + (part.Length * LegacyBitmapFont.Advance - 1) * pixel / 2;
                renderer.CenteredText(part, (float)center, (float)(bounds.Y + row++ * 10 * pixel), (float)pixel, MainMenuStyle.Text);
            }
        }
    }
}
