// $begin{copyright}
//
// This file is part of WebSharper
//
// Copyright (c) 2008-2026 IntelliFactory
//
// Licensed under the Apache License, Version 2.0 (the "License"); you
// may not use this file except in compliance with the License.  You may
// obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or
// implied.  See the License for the specific language governing
// permissions and limitations under the License.
//
// $end{copyright}
namespace WebSharper.ChartJs

open WebSharper
open WebSharper.JavaScript
open WebSharper.InterfaceGenerator

module Definition =

    /// The data set classes are plain objects created by this binding, chart.js has no types of these names
    let DataSetClass name = Class name

    let Class name = 
        Class name
        |> Import name "chart.js/auto"

    let ChartClass =
        Class "Chart"

    let PositionString =
        Pattern.EnumStrings "PositionString" [
            "top"
            "left"
            "bottom"
            "right"
            "chartArea"
        ]

    let AlignString =
        Pattern.EnumStrings "AlignString" [
            "start"
            "center"
            "end"
        ]

    let ChartType =
        Pattern.EnumStrings "ChartType" [
            "line"
            "bar"
            "radar"
            "doughnut"
            "pie"
            "polarArea"
            "bubble"
            "scatter"
        ]

    /// The `mode` argument of `chart.update(mode)`.
    let UpdateMode =
        Pattern.EnumStrings "UpdateMode" [
            "resize"
            "reset"
            "none"
            "hide"
            "show"
            "default"
            "active"
        ]

    let ADataSet =
        Pattern.Config "ADataSet" {
            Required = []
            Optional = [
                "label", T<string>
                "order", T<int>
                "hidden", T<bool>
                "parsing", T<bool> + T<obj>
                "normalized", T<bool>
            ]
        }

    let FontStyle =
        Pattern.EnumStrings "FontStyle" [
            "normal"
            "italic"
            "oblique"
            "initial"
            "inherit"
        ]

    let Font =
        Pattern.Config "Font" {
            Required = []
            Optional = [
                "family", T<string>
                "size", T<int>
                "style", FontStyle.Type
                "weight", T<string>
                "lineHeight", T<float> + T<string>
            ]
        }
    
    let PointStyle =
        Pattern.EnumStrings "PointStyle" [
            "circle"
            "cross"
            "crossRot"
            "dash"
            "line"
            "rect"
            "rectRounded"
            "rectRot"
            "star"
            "triangle"
        ]

    let PaddingDirections =
        Pattern.Config "PaddingDirections" {
            Required = []
            Optional = [
                "top", T<int>
                "left", T<int>
                "bottom", T<int>
                "right", T<int>
            ]
        }

    let PaddingXY =
        Pattern.Config "PaddingXY" {
            Required = []
            Optional = [
                "x", T<int>
                "y", T<int>
            ]
        }

    let Padding = T<int> + PaddingDirections.Type + PaddingXY.Type

    let Fill =
        Pattern.Config "Fill" {
            Required = []
            Optional = [
                "target", T<int> + T<float> + T<string> + T<bool> + T<obj>
                "above", T<string>
                "below", T<string>
            ]
        }

    let ChartData =
        Pattern.Config "ChartData" {
            Required = 
                []
            Optional =
                [
                    "datasets", !| ADataSet.Type
                    "labels", T<string []>
                    "xLabels", T<string []>
                    "yLabels", T<string []>
                ]
        }

    let ActiveElement =
        Pattern.Config "ActiveElement" {
            Required = []
            Optional = [
                // A Chart.js element (point, bar, arc, ...), not a DOM element.
                "element", T<obj>
                "datasetIndex", T<int>
                "index", T<int>
            ]
        }

    /// The `{ datasetIndex, index }` pairs `chart.setActiveElements` takes.
    let ActiveDataPoint =
        Pattern.Config "ActiveDataPoint" {
            Required = [
                "datasetIndex", T<int>
                "index", T<int>
            ]
            Optional = []
        }

    let ChartArea =
        Pattern.Config "ChartArea" {
            Required = []
            Optional = [
                "top", T<float>
                "left", T<float>
                "right", T<float>
                "bottom", T<float>
                "width", T<float>
                "height", T<float>
            ]
        }

    let ChartSize =
        Pattern.Config "ChartSize" {
            Required = []
            Optional = [
                "width", T<float>
                "height", T<float>
            ]
        }

    /// The event Chart.js passes to `onClick`/`onHover` and the legend handlers.
    /// The original DOM event is in `Native`.
    let ChartEvent =
        Pattern.Config "ChartEvent" {
            Required = []
            Optional = [
                "type", T<string>
                "native", T<Dom.Event>
                "x", T<float>
                "y", T<float>
            ]
        }

    let ScaleType =
        Pattern.EnumStrings "ScaleType" [
            "category"
            "linear"
            "logarithmic"
            "time"
            "timeseries"
            "radialLinear"
        ]
              
    let JoinStyle =
        Pattern.EnumStrings "JoinStyle" [
            "bevel"
            "round"
            "miter"
        ]

    let ArcBorderAlign =
        Pattern.EnumStrings "ArcBorderAlign" [
            "center"
            "inner"
        ]

    let ArcConfig =
        Pattern.Config "ArcConfig" {
            Required = []
            Optional =
                [
                    "angle", T<int> + T<float>
                    "backgroundColor", T<string> + !| T<string>
                    "borderAlign", ArcBorderAlign.Type
                    "borderColor",  T<string> + !| T<string>
                    "borderDash", T<float []>
                    "borderDashOffset", T<float>
                    "borderJoinStyle", JoinStyle.Type
                    "borderRadius", T<int> + T<obj>
                    "borderWidth", T<int>
                    "circular", T<bool>
                    "hoverOffset", T<int>
                    "offset", T<int>
                    "spacing", T<int>
                ]
        }

    let BarConfig =
        Pattern.Config "BarConfig" {
            Required = []
            Optional = [
                "backgroundColor", T<string> + !| T<string>
                "base", T<float>
                "borderWidth", T<int>
                "borderColor", T<string> + !| T<string>
                "borderSkipped", T<string>
                "borderRadius", T<int> + T<obj>
                "hoverBorderRadius", T<int> + T<obj>
                "inflateAmount", T<float> + T<string>
                "pointStyle", PointStyle.Type // + Image
            ]
        }

    let LineConfig =
        Pattern.Config "LineConfig" {
            Required = []
            Optional =
                [
                    "tension", T<float>
                    "backgroundColor", T<string> + !| T<string>
                    "borderWidth", T<int>
                    "borderColor", T<string> + !| T<string>
                    "borderCapStyle", T<string>
                    "borderDash", T<float []>
                    "borderDashOffset", T<float>
                    "borderJoinStyle", JoinStyle.Type
                    "capBezierPoints", T<bool>
                    "cubicInterpolationMode", T<string>
                    "fill", T<bool> + T<string> + Fill.Type
                    "stepped", T<bool> + T<string>
                    "spanGaps", T<bool> + T<float>
                    "segment", T<obj>
                ]
        }

    let PointConfig =
        Pattern.Config "PointConfig" {
            Required = []
            Optional = [
                    "radius", T<float>
                    "pointStyle", PointStyle.Type // + Image
                    "rotation", T<int>
                    "backgroundColor", T<string> + !| T<string>
                    "borderWidth", T<int>
                    "borderColor", T<string> + !| T<string>
                    "hitRadius", T<int>
                    "hoverRadius", T<int>
                    "hoverBackgroundColor", T<string> + !| T<string>
                    "hoverBorderColor", T<string> + !| T<string>
                    "hoverBorderWidth", T<int>
                    "drawActiveElementsOnTop", T<bool>
                ]
        }

    let ElementConfig =
        Pattern.Config "ElementConfig" {
            Required = []
            Optional =
                [
                    "arc", ArcConfig.Type
                    "line", LineConfig.Type
                    "point", PointConfig.Type
                    "bar", BarConfig.Type
                ]
        }

    let CrossAlign =
        Pattern.EnumStrings "CrossAlign" [
            "near"
            "center"
            "far"
        ]

    let TickSource =
        Pattern.EnumStrings "TickSource" [
            "auto"
            "data"
            "labels"
        ]

    let TickMajor =
        Pattern.Config "TickMajor" {
            Required = []
            Optional = [
                ("enabled", T<bool>)
            ]
        }

    /// A tick, as passed to a tick `callback`.
    let Tick =
        Pattern.Config "Tick" {
            Required = []
            Optional = [
                "value", T<float>
                "label", T<string> + T<string []>
                "major", T<bool>
            ]
        }

    let TickConfig =
        Pattern.Config "TickConfig" {
            Required = []
            Optional =
                [
                    "backdropColor", T<string> + !| T<string>
                    "backdropPadding", Padding
                    "callback", T<float> * T<int> * !| Tick ^-> T<obj>
                    "display", T<bool>
                    "color", T<string> + !| T<string>
                    "font", Font.Type
                    "major", TickMajor.Type
                    "padding", T<int>
                    "showLabelBackdrop", T<bool>
                    "textStrokeColor", T<string> + !| T<string>
                    "textStrokeWidth", T<int>
                    "z", T<int>
                ]
        }

    let CartesianTick =
        Pattern.Config "CartesianTick" {
            Required = []
            Optional = [
                "align", AlignString.Type
                "crossAlign", CrossAlign.Type
                "sampleSize", T<int>
                "autoSkip", T<bool>
                "autoSkipPadding", T<int>
                "includeBounds", T<bool>
                "labelOffset", T<int>
                "maxRotation", T<int>
                "maxTicksLimit", T<int>
                "minRotation", T<int>
                "mirror", T<bool>
            ]
        }
        |=> Inherits TickConfig

    let LinearTick =
        Pattern.Config "LinearTick" {
            Required = []
            Optional = [
                "count", T<int>
                "format", T<obj>
                "precision", T<int>
                "stepSize", T<int> + T<float>
            ]
        }
        |=> Inherits CartesianTick

    let TimeTick =
        Pattern.Config "TimeTick" {
            Required = []
            Optional = [
                "source", TickSource.Type
                "stepSize", T<int> + T<float>
            ]
        }
        |=> Inherits CartesianTick

    let LinearRadialTick =
        Pattern.Config "LinearRadialTick"  {
            Required = []
            Optional = [
                "count", T<int>
                "format", T<obj>
                "maxTicksLimit", T<int>
                "precision", T<int> + T<float>
                "stepSize", T<int> + T<float>
            ]
        }
        |=> Inherits TickConfig

    /// The axis line (`scales.<id>.border`); Chart.js 4 moved it out of `grid`.
    let ScaleBorder =
        Pattern.Config "ScaleBorder" {
            Required = []
            Optional = [
                "display", T<bool>
                "color", T<string>
                "width", T<int>
                "dash", T<float []>
                "dashOffset", T<float>
                "z", T<int>
            ]
        }

    let ScaleGrid =
        Pattern.Config "ScaleGrid" {
            Required = []
            Optional = [
                "circular", T<bool>
                "color", T<string> + !| T<string>
                "display", T<bool>
                "drawOnChartArea", T<bool>
                "drawTicks", T<bool>
                "lineWidth", T<int>
                "offset", T<bool>
                "tickBorderDash", T<int []> + T<float []>
                "tickBorderDashOffset", T<int> + T<float>
                "tickColor", T<string> + !| T<string>
                "tickLength", T<int>
                "tickWidth", T<int>
                "z", T<int>
            ]
        }

    let Scale =
        Pattern.Config "Scale" {
            Required = []
            Optional =
                [
                    "type", ScaleType.Type
                    "alignToPixels", T<bool>
                    "backgroundColor", T<string> + !| T<string>
                    "clip", T<bool>
                    "display", T<bool> + T<string>
                    "grid", ScaleGrid.Type
                    "min", T<int> + T<string> + T<float>
                    "max", T<int> + T<string> + T<float>
                    "reverse", T<bool>
                    "stacked", T<bool> + T<string>
                    "suggestedMax", T<int> + T<float>
                    "suggestedMin", T<int> + T<float>
                    "ticks", TickConfig.Type
                    "weight", T<int>

                    "beforeUpdate", TSelf ^-> T<unit>
                    "beforeSetDimensions", TSelf ^-> T<unit>
                    "afterSetDimensions", TSelf ^-> T<unit>
                    "beforeDataLimits", TSelf ^-> T<unit>
                    "afterDataLimits", TSelf ^-> T<unit>
                    "beforeBuildTicks", TSelf ^-> T<unit>
                    "afterBuildTicks", TSelf ^-> T<unit>
                    "beforeTickToLabelConversion", TSelf ^-> T<unit>
                    "afterTickToLabelConversion", TSelf ^-> T<unit>
                    "beforeCalculateLabelRotation", TSelf ^-> T<unit>
                    "afterCalculateLabelRotation", TSelf ^-> T<unit>
                    "beforeFit", TSelf ^-> T<unit>
                    "afterFit", TSelf ^-> T<unit>
                    "afterUpdate", TSelf ^-> T<unit>
                ]
        }

    let ScaleAxis =
        Pattern.EnumStrings "ScaleAxis" [
            "x"
            "y"
        ]

    let ScaleBound =
        Pattern.EnumStrings "ScaleBound" [
            "data"
            "ticks"
        ]

    let ScalePosition =
        Pattern.EnumStrings "ScalePosition" [
            "top"
            "left"
            "bottom"
            "right"
        ]

    let ScaleAdapter =
        Pattern.Config "ScaleAdapter" {
            Required = []
            Optional = [
                ("date", T<obj>)
            ]
        }

    let TimeUnit =
        Pattern.EnumStrings "TimeUnit" [
            "millisecond"
            "second"
            "minute"
            "hour"
            "day"
            "week"
            "month"
            "quarter"
            "year"
        ]

    let DisplayFormat =
        Pattern.Config "DisplayFormat" {
            Required = []
            Optional = [
                "millisecond", T<string>
                "second", T<string>
                "minute", T<string>
                "hour", T<string>
                "day", T<string>
                "week", T<string>
                "month", T<string>
                "quarter", T<string>
                "year", T<string>
            ]
        }

    let ScaleTime =
        Pattern.Config "ScaleTime" {
            Required = []
            Optional = [
                "displayFormats", DisplayFormat.Type + T<obj>
                "isoWeekday", T<bool> + T<int>
                "parser", T<string> + (T<obj> ^-> T<float>)
                "round", T<string>
                "tooltipFormat", T<string>
                "unit", TimeUnit.Type
                "minUnit", TimeUnit.Type
            ]
        }

    let Axis =
        Pattern.EnumStrings "Axis" [
            "x"
            "y"
            "xy"
            "r"
        ]

    let PointLabel =
        Pattern.Config "PointLabel" {
            Required = []
            Optional = [
                "backdropColor", T<string> + !| T<string>
                "backdropPadding", Padding
                "borderRadius", T<int> + T<obj>
                "display", T<bool> + T<string>
                "callback", T<string> * T<int> ^-> T<obj>
                "centerPointLabels", T<bool>
                "color", T<string> + !| T<string>
                "font", Font.Type
                "padding", T<int>
            ]
        }

    let ScaleTitle =
        Pattern.Config "ScaleTitle" {
            Required = []
            Optional = [
                "display", T<bool>
                "align", AlignString.Type
                "text", T<string> + T<string []>
                "color", T<string> + !| T<string>
                "strokeColor", T<string>
                "strokeWidth", T<int>
                "font", Font.Type
                "padding", Padding
            ]
        }

    let AxisPosition =
        Pattern.EnumStrings "AxisPosition" [
            "top"
            "left"
            "bottom"
            "right"
            "center"
        ]

    let CartesianAxis =
        Pattern.Config "CartesianAxis" {
            Required = []
            Optional = [
                "bounds", ScaleBound.Type
                "position", AxisPosition.Type + T<obj>
                "axis", ScaleAxis.Type
                "offset", T<bool>
                "title", ScaleTitle.Type
                "border", ScaleBorder.Type
                "stack", T<string>
                "stackWeight", T<float>
            ]
        }
        |=> Inherits Scale

    let CategoryAxis =
        Pattern.Config "CategoryAxis" {
            Required = []
            Optional = [
                "min", T<string> + T<int>
                "max", T<string> + T<int>
                "labels", T<string []> + T<string [][]>
            ]
        }
        |=> Inherits CartesianAxis

    let LinearAxis =
        Pattern.Config "LinearAxis" {
            Required = []
            Optional = [
                "beginAtZero", T<bool>
                "grace", T<int> + T<float> + T<string>
            ]
        }
        |=> Inherits CartesianAxis

    let LogarithmicAxis =
        Pattern.Config "LogarithmicAxis" {
            Required = []
            Optional = [
                ("format", T<obj>)
            ]
        }
        |=> Inherits CartesianAxis

    /// A `time` axis. Chart.js needs a date adapter for it, for example the
    /// `chartjs-adapter-date-fns` npm package imported once in your app.
    let TimeAxis =
        Pattern.Config "TimeAxis" {
            Required = []
            Optional = [
                "adapters", ScaleAdapter.Type
                "time", ScaleTime.Type
                "offsetAfterAutoskip", T<bool>
            ]
        }
        |=> Inherits CartesianAxis
    
    let TimeSeriesAxis = Pattern.Config "TimeSeriesAxis" {Required = []; Optional = []} |=> Inherits TimeAxis

    let AngleLine =
        Pattern.Config "AngleLine" {
            Required = []
            Optional = [
                "display", T<bool>
                "color", T<string> + !| T<string>
                "lineWidth", T<int>
                "borderDash", T<int []> + T<float []>
                "borderDashOffset", T<int> + T<float>
            ]
        }


    let LinearRadialAxis = 
        Pattern.Config "LinearRadialAxis" {
            Required = []
            Optional = [
                "animate", T<bool>
                "angleLines", AngleLine.Type
                "beginAtZero", T<bool>
                "pointLabels", PointLabel.Type
                "startAngle", T<int> + T<float>
            ]
        }
        |=> Inherits CartesianAxis

    let LayoutConfig =
        Pattern.Config "LayoutConfig" {
            Required =
                [
                    ("padding", Padding)
                ]
            Optional = [
                ("autoPadding", T<bool>)
            ]
        }

    let TitlePosition =
        Pattern.EnumStrings "TitlePosition" [
            "top"
            "left"
            "bottom"
            "right"
        ]

    let TitleConfig =
        Pattern.Config "TitleConfig" {
            Required = []
            Optional =
                [
                    "align", AlignString.Type
                    "color", T<string> + !| T<string>
                    "display", T<bool>
                    "fullSize", T<bool>
                    "position", TitlePosition.Type
                    "font", Font.Type
                    "padding", Padding
                    "text", T<string> + T<string []>
                ]
        }

    let LegendTitleConfig =
        Pattern.Config "LegendTitleConfig" {
            Required = []
            Optional =
                [
                    "color", T<string> + !| T<string>
                    "display", T<bool>
                    "font", Font.Type
                    "padding", Padding
                    "position", AlignString.Type
                    "text", T<string>
                ]
        }

    /// Horizontal text alignment (`left`, `center`, `right`), used by the
    /// tooltip and the legend labels.
    let TooltipTextAlign =
        Pattern.EnumStrings "TooltipTextAlign" [
            "left"
            "right"
            "center"
        ]

    let LegendItem =
        Class "LegendItem"
        |+> Instance [
            "text" =@ T<string>
            "borderRadius" =@ T<int> // + BorderRadius.Type
            "datasetIndex" =@ T<int>
            "index" =@ T<int>
            "textAlign" =@ T<string>
            "fillStyle" =@ T<string>
            "fontColor" =@ T<string> + !| T<string>
            "hidden" =@ T<bool>
            "lineCap" =@ T<string>
            "lineDash" =@ T<float []>
            "lineDashOffset" =@ T<float>
            "lineJoin" =@ T<string>
            "lineWidth" =@ T<int>
            "strokeStyle" =@ T<string>
            "pointStyle" =@ PointStyle.Type // + Image
            "rotation" =@ T<int>
        ]

    let LegendLabelConfig =
        Pattern.Config "LabelConfig" {
            Required = []
            Optional =
                [
                    "boxWidth", T<int>
                    "boxHeight", T<int>
                    "borderRadius", T<int>
                    "color", T<string>
                    "font", Font.Type
                    "padding", Padding
                    "generateLabels", ChartClass ^-> Type.ArrayOf LegendItem
                    "filter", LegendItem * T<obj> ^-> T<bool>
                    "sort", (LegendItem.Type * LegendItem.Type * T<obj> ^-> T<int>)
                    "pointStyle", PointStyle.Type // + Image
                    "pointStyleWidth", T<int>
                    "textAlign", TooltipTextAlign.Type
                    "usePointStyle", T<bool>
                    "useBorderRadius", T<bool>
                ]
        }

    /// The legend instance passed to the legend handlers.
    let LegendElement =
        Class "LegendElement"
        |+> Instance [
            "chart" =? ChartClass
            "legendItems" =? !| LegendItem
        ]

    let LegendConfig =
        Pattern.Config "LegendConfig" {
            Required = []
            Optional =
                [
                    "display", T<bool>
                    "position", PositionString.Type
                    "align", AlignString.Type
                    "maxHeight", T<int>
                    "maxWidth", T<int>
                    "fullSize", T<bool>
                    "onClick", (ChartEvent * LegendItem * LegendElement ^-> T<unit>)
                    "onHover", (ChartEvent * LegendItem * LegendElement ^-> T<unit>)
                    "onLeave", (ChartEvent * LegendItem * LegendElement ^-> T<unit>)
                    "reverse", T<bool>
                    "labels", LegendLabelConfig.Type
                    "rtl", T<bool>
                    "textDirection", T<string>
                    "title", LegendTitleConfig.Type
                ]
        }

    let InteractionMode =
        Pattern.EnumStrings "InteractionMode" [
            "point"
            "nearest"
            "index"
            "dataset"
            "x"
            "y"
        ]

    let TooltipItem = 
        Pattern.Config "TooltipItem" {
            Required = []
            Optional =
                [
                    "chart", ChartClass.Type
                    "label", T<string>
                    "parsed", T<obj>
                    "raw", T<obj>
                    "formattedValue", T<string>
                    "dataset", T<obj>
                    "datasetIndex", T<int>
                    "dataIndex", T<int>
                    // A Chart.js element (point, bar, arc, ...).
                    "element", T<obj>
                ]
        }

    let LabelColor =
        Pattern.Config "LabelColor" {
            Required =
                [
                    "borderColor", T<string> + !| T<string>
                    "backgroundColor", T<string> + !| T<string>
                ]
            Optional = [
                "borderWidth", T<int>
                "borderDash", T<float []>
                "borderDashOffset", T<float>
                "borderRadius", T<int> + T<obj>
            ]
        }

    /// What the tooltip `labelPointStyle` callback returns.
    let LabelPointStyle =
        Pattern.Config "LabelPointStyle" {
            Required = [
                "pointStyle", PointStyle.Type
                "rotation", T<int>
            ]
            Optional = []
        }


    let TooltipCallbacks =
        Pattern.Config "TooltipCallbacks" {
            Required = []
            Optional =
                [
                    "beforeTitle", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "title", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "afterTitle", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "beforeBody", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "beforeLabel", TooltipItem * T<obj> ^-> T<string []>
                    "label", TooltipItem * T<obj> ^-> T<string []>
                    "labelColor", TooltipItem ^-> LabelColor
                    "labelTextColor", TooltipItem ^-> T<string>
                    "labelPointStyle", TooltipItem ^-> LabelPointStyle
                    "afterLabel", TooltipItem * T<obj> ^-> T<string []>
                    "afterBody", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "beforeFooter", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "footer", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                    "afterFooter", Type.ArrayOf TooltipItem * T<obj> ^-> T<string []>
                ]
        }

    let TooltipPosition =
        Pattern.EnumStrings "TooltipPosition" [
            "average"
            "nearest"
        ]


    let TooltipXAlign =
        Pattern.EnumStrings "TooltipXAlign" [
            "left"
            "center"
            "right"
        ]

    let TooltipYAlign =
        Pattern.EnumStrings "TooltipYAlign" [
            "top"
            "center"
            "bottom"
        ]

    let TooltipModes =
        Pattern.EnumStrings "TooltipModes" [
            "point"
            "nearest"
            "index"
            "dataset"
            "x"
            "y"
        ]

    /// The context a scriptable option function receives.
    let Context =
        Pattern.Config "Context" {
            Required = []
            Optional = [
                "chart", ChartClass.Type
                "type", T<string>
                "mode", T<string>
                "active", T<bool>
                "label", T<string>
                "parsed", T<obj>
                "raw", T<obj>
                "formattedValue", T<string>
                "dataset", T<obj>
                "datasetIndex", T<int>
                "dataIndex", T<int>
                // A Chart.js element (point, bar, arc, ...).
                "element", T<obj>
            ]
        }

    /// The tooltip model: what an `external` tooltip handler renders.
    let TooltipModel =
        Class "TooltipModel"
        |+> Instance [
            "chart" =? ChartClass
            "dataPoints" =? !| TooltipItem
            "opacity" =? T<float>
            "x" =? T<float>
            "y" =? T<float>
            "width" =? T<float>
            "height" =? T<float>
            "caretX" =? T<float>
            "caretY" =? T<float>
            "xAlign" =? TooltipXAlign
            "yAlign" =? TooltipYAlign
            "title" =? T<string []>
            "beforeBody" =? T<string []>
            "body" =? T<obj []>
            "afterBody" =? T<string []>
            "footer" =? T<string []>
            "labelColors" =? !| LabelColor
            "labelTextColors" =? T<string []>
            "getActiveElements" => T<unit> ^-> !| ActiveElement
        ]

    /// The argument of the tooltip `external` handler.
    let TooltipContext =
        Pattern.Config "TooltipContext" {
            Required = []
            Optional = [
                "chart", ChartClass.Type
                "tooltip", TooltipModel.Type
            ]
        }

    let TooltipConfig =
        Pattern.Config "TooltipConfig" {
            Required = []
            Optional =
                [
                    "enabled", T<bool>
                    "external", TooltipContext.Type ^-> T<unit>
                    "mode", TooltipModes.Type
                    "intersect", T<bool>
                    "axis", Axis.Type
                    "includeInvisible", T<bool>
                    "boxPadding", T<int>
                    "position", TooltipPosition.Type
                    "callbacks", TooltipCallbacks.Type
                    "itemSort", T<obj> * T<obj> * !?T<obj> ^-> T<int>
                    "filter", T<obj> * !?T<obj> ^-> T<bool>
                    "backgroundColor", T<string> + !| T<string>
                    "titleColor", T<string> + !| T<string>
                    "titleFont", Font.Type
                    "titleAlign", TooltipTextAlign.Type
                    "titleSpacing", T<float> + T<int>
                    "titleMarginBottom", T<float> + T<int>
                    "bodyColor", T<string> + !| T<string>
                    "bodyFont", Font.Type
                    "bodyAlign", TooltipTextAlign.Type
                    "bodySpacing", T<float> + T<int>
                    "footerColor", T<string> + !| T<string>
                    "footerFont", Font.Type
                    "footerAlign", TooltipTextAlign.Type
                    "footerSpacing", T<float> + T<int>
                    "footerMarginTop", T<float> + T<int>
                    "padding", Padding
                    "caretPadding", T<int>
                    "caretSize", T<int>
                    "cornerRadius", T<float>
                    "multiKeyBackground", T<string>
                    "displayColors", T<bool> + !| T<string>
                    "boxWidth", T<int>
                    "boxHeight", T<int>
                    "usePointStyle", T<bool>
                    "borderColor", T<string> + !| T<string>
                    "borderWidth", T<int>
                    "rtl", T<bool>
                    "textDirection", T<string>
                    "xAlign", TooltipXAlign.Type
                    "yAlign", TooltipYAlign.Type
                ]
        }

    let Easing =
        Pattern.EnumStrings "Easing" [
            "linear"
            "easeInQuad"
            "easeOutQuad"
            "easeInOutQuad"
            "easeInCubic"
            "easeOutCubic"
            "easeInOutCubic"
            "easeInQuart"
            "easeOutQuart"
            "easeInOutQuart"
            "easeInQuint"
            "easeOutQuint"
            "easeInOutQuint"
            "easeInSine"
            "easeOutSine"
            "easeInOutSine"
            "easeInExpo"
            "easeOutExpo"
            "easeInOutExpo"
            "easeInCirc"
            "easeOutCirc"
            "easeInOutCirc"
            "easeInElastic"
            "easeOutElastic"
            "easeInOutElastic"
            "easeInBack"
            "easeOutBack"
            "easeInOutBack"
            "easeInBounce"
            "easeOutBounce"
            "easeInOutBounce"
        ]

    /// The event passed to `animation.onProgress` / `onComplete`.
    let AnimationCallbackObj =
        Class "AnimationCallbackObj"
        |+> Instance [
            "chart" =? ChartClass
            "currentStep" =? T<float>
            "numSteps" =? T<float>
            "initial" =? T<bool>
        ]

    let Animation =
        Pattern.Config "Animation" {
            Required = []
            Optional =
                [
                    "duration", T<int>
                    "easing", Easing.Type
                    "delay", T<int>
                    "loop", T<bool>

                    "onProgress", AnimationCallbackObj ^-> T<unit>
                    "onComplete", AnimationCallbackObj ^-> T<unit>
                ]
        }
        |> WithTSType "any" // not the DOM or JavaScript type of this name

    let Animations =
        Pattern.Config "Animations" {
            Required = []
            Optional = [
                "properties", T<string []>
                "type", T<string>
                "from", T<int> + T<string> + T<bool>
                "to", T<int> + T<string> + T<bool>
                "fn", 
                    T<float> ^-> T<float> ^-> T<float> +
                    T<string> ^-> T<string> ^-> T<float> +
                    T<bool> ^-> T<bool> ^-> T<float>
            ]
        }

    let Event =
        Pattern.EnumStrings "Event" [
            "mousemove"
            "mouseout"
            "mouseenter"
            "mousedown"
            "mouseup"
            "click"
            "dblclick"
            "contextmenu"
            "keydown"
            "keypress"
            "keyup"
            "touchstart"
            "touchmove"
            "touchend"
        ]
        |> WithTSType "any" // not the DOM or JavaScript type of this name

    let DecimationAlgorithm =
        Pattern.EnumStrings "DecimationAlgorithm" [
            "lttb"
            "min-max"
        ]

    let Decimation =
        Pattern.Config "Decimation" {
            Required = []
            Optional = [
                "enabled", T<bool>
                "algorithm", DecimationAlgorithm.Type
                "samples", T<int> + T<float>
                "threshold", T<int>
            ]
        }

    let ColorsConfig =
        Pattern.Config "ColorsConfig" {
            Required = []
            Optional = [
                "enabled", T<bool>
                "forceOverride", T<bool>
            ]
        }

    let FillerDrawTime =
        Pattern.EnumStrings "FillerDrawTime" [
            "beforeDraw"
            "beforeDatasetDraw"
            "beforeDatasetsDraw"
        ]

    let FillerConfig =
        Pattern.Config "FillerConfig" {
            Required = []
            Optional = [
                "drawTime", FillerDrawTime.Type
                "propagate", T<bool>
            ]
        }

    let Interaction =
        Pattern.Config "Interaction" {
            Required = []
            Optional = [
                "mode", InteractionMode.Type
                "intersect", T<bool>
                "axis", Axis.Type
                "includeInvisible", T<bool>
            ]
        }

    let Anim =
        Pattern.Config "Anim" {
            Required = []
            Optional = [
                "animation", Animation.Type
                "animations", Animations.Type
            ]
        }

    let Transition =
        Pattern.Config "Transition" {
            Required = []
            Optional = [
                "active", Anim.Type
                "hide", Anim.Type
                "reset", Anim.Type
                "resize", Anim.Type
                "show", Anim.Type
            ]
        }

    let Plugin =
        Pattern.Config "Plugin" {
            Required = []
            Optional = [
                "legend", LegendConfig.Type
                "title", TitleConfig.Type
                "subtitle", TitleConfig.Type
                "tooltip", TooltipConfig.Type
                "decimation", Decimation.Type
                "colors", ColorsConfig.Type
                "filler", FillerConfig.Type
            ]
        }
        |> WithTSType "any" // not the DOM or JavaScript type of this name

    let Options =
        Pattern.Config "Options" {
            Required = []
            Optional =
                [
                    "responsive", T<bool>
                    "maintainAspectRatio", T<bool>
                    "aspectRatio", T<int> + T<float>
                    "onResize", (ChartClass * ChartSize ^-> T<unit>)
                    "resizeDelay", T<int>
                    "devicePixelRatio", T<int> + T<float>
                    "locale", T<string>
                    "indexAxis", ScaleAxis.Type
                    "clip", T<int> + T<obj>
                    "color", T<string>
                    "backgroundColor", T<string> + !| T<string>
                    "borderColor", T<string> + !| T<string>
                    "hoverBackgroundColor", T<string> + !| T<string>
                    "hoverBorderColor", T<string> + !| T<string>
                    "font", Font.Type
                    "parsing", T<bool> + T<obj>
                    "normalized", T<bool>
                    "interaction", Interaction.Type
                    "hover", Interaction.Type
                    "events", !| Event.Type
                    "onHover", (ChartEvent * !| ActiveElement * ChartClass ^-> T<unit>)
                    "onClick", (ChartEvent * !| ActiveElement * ChartClass ^-> T<unit>)
                    "animation", Animation.Type + T<bool>
                    // A map from property name (or group, e.g. "colors") to an `Animations` config.
                    "animations", T<obj>
                    "transitions", Transition.Type
                    "layout", LayoutConfig.Type
                    "plugins", Plugin.Type
                    "elements", ElementConfig.Type + !| ElementConfig.Type
                    // A map from scale id ("x", "y", "r", ...) to an axis config.
                    "scales", T<obj>
                    // Per-chart-type dataset defaults, e.g. { line: { ... } }.
                    "datasets", T<obj>
                ]
        }

    let ChartCreate =
        Pattern.Config "ChartCreate" {
            Required =
                [
                    "data", ChartData.Type
                    "options", Options.Type
                ]
            Optional = [
                // The chart type. Chart.js uses it for the chart-wide defaults,
                // e.g. a doughnut/pie legend lists the data labels.
                "type", ChartType.Type
                // Inline plugins for this chart only.
                "plugins", !| T<obj>
            ]
        }

    let ScatterDataObject =
        Pattern.Config "ScatterDataObject" {
            Required = [
                "x", T<int> + T<float>
                "y", T<int> + T<float>
            ]
            Optional = []
        }

    let LineChartDataSet =
        DataSetClass "LineChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'line'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "borderCapStyle", T<string>
            "borderColor", T<string> + !| T<string>
            "borderDash", T<float []>
            "borderDashOffset", T<float>
            "borderJoinStyle", T<string>
            "borderWidth", T<int>
            "clip", T<int> + T<obj>
            "cubicInterpolationMode", T<string>
            "data", T<int []> + T<float []> + !| ScatterDataObject
            "drawActiveElementsOnTop", T<bool>
            "fill", T<bool> + Fill.Type
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderCapStyle", T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderDash", T<int []>
            "hoverBorderDashOffset", T<int>
            "hoverBorderJoinStyle", T<string>
            "hoverBorderWidth", T<int>
            "indexAxis", T<string>
            "pointBackgroundColor", T<string> + !| T<string>
            "pointBorderColor", T<string> + !| T<string>
            "pointBorderWidth", T<int>
            "pointHitRadius", T<int>
            "pointHoverBackgroundColor", T<string> + !| T<string>
            "pointHoverBorderColor", T<string> + !| T<string>
            "pointHoverBorderWidth", T<int>
            "pointHoverRadius", T<int>
            "pointRadius", T<int>
            "pointRotation", T<int>
            "pointStyle", PointStyle.Type // + Image
            "segment", T<obj>
            "showLine", T<bool>
            "spanGaps", T<bool>
            "stack", T<string>
            "stepped", T<bool> + T<string>
            "tension", T<float>
            "xAxisID", T<string>
            "yAxisID", T<string>
            "radius", T<int>
        ]

    let BarChartXAxes =
        Pattern.Config "BarChartXAxes" {
            Required = []
            Optional =
                [
                    "stacked", T<bool>
                    "barThickness", T<int>
                    "categoryPercentage", T<float>
                    "barPercentage", T<float>
                ]
        }
        |=> Inherits Scale

    let BarChartYAxes =
        Pattern.Config "BarChartYAxes" {
            Required = []
            Optional =
                [
                    "stacked", T<bool>
                    "barThickness", T<int>
                ]
        }
        |=> Inherits Scale

    let BarChartDataSet =
        DataSetClass "BarChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'bar'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "base", T<int>
            "barPercentage", T<float>
            "barThickness", T<int> + T<string>
            "borderColor", T<string> + !| T<string>
            "borderSkipped", T<string>
            "borderWidth", T<int>
            "borderRadius", T<int>
            "categoryPercentage", T<float>
            "clip", T<int> + T<obj>
            "data", T<int []> + T<float []> + !| ScatterDataObject
            "grouped", T<bool>
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderWidth", T<int>
            "hoverBorderRadius", T<int>
            "indexAxis", T<string>
            "inflateAmount", T<float> + T<string>
            "maxBarThickness", T<int>
            "minBarLength", T<int>
            "pointStyle", PointStyle.Type // + Image
            "skipNull", T<bool>
            "stack", T<string>
            "xAxisID", T<string>
            "yAxisID", T<string>
        ]

    let RadarChartDataSet =
        DataSetClass "RadarChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'radar'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "borderCapStyle", T<string>
            "borderColor", T<string> + !| T<string>
            "borderDash", T<float []>
            "borderDashOffset", T<float>
            "borderJoinStyle", T<string>
            "borderWidth", T<int>
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderCapStyle", T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderDash", T<int []>
            "hoverBorderDashOffset", T<int>
            "hoverBorderJoinStyle", T<string>
            "hoverBorderWidth", T<int>
            "clip", T<int> + T<obj>
            "data", T<int []> + T<float []>
            "fill", T<bool> + Fill.Type
            "tension", T<float>
            "pointBackgroundColor", T<string> + !| T<string>
            "pointBorderColor", T<string> + !| T<string>
            "pointBorderWidth", T<int>
            "pointHitRadius", T<int> + T<int []>
            "pointHoverBackgroundColor", T<string> + !| T<string>
            "pointHoverBorderColor", T<string> + !| T<string>
            "pointHoverBorderWidth", T<int>
            "pointHoverRadius", T<int>
            "pointRadius", T<int> + T<int []>
            "pointRotation", T<int>
            "pointStyle", PointStyle.Type // + Image
            "showLine", T<bool>
            "spanGaps", T<bool>
        ]

    let RadarChartOptions =
        Pattern.Config "RadarChartOptions" {
            Required = []
            Optional =
                [
                    "spanGaps", T<bool> + T<float>
                    "showLine", T<bool>
                ]
        }
        |=> Inherits Options

    let PolarAreaChartDataSet =
        DataSetClass "PolarAreaChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'polarArea'}"
        ]
        |+> Pattern.OptionalFields [
            "angle", T<int> + T<float>
            "backgroundColor", T<string> + !| T<string>
            "borderAlign", T<string>
            "borderColor", T<string> + !| T<string>
            "borderDash", T<float []>
            "borderDashOffset", T<float>
            "borderJoinStyle", JoinStyle.Type
            "borderRadius", T<int> + T<obj>
            "borderWidth", T<int>
            "circular", T<bool>
            "clip", T<int> + T<obj>
            "data", T<int []> + T<float []>
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderWidth", T<int>
            "hoverOffset", T<int>
            "offset", T<int>
            "spacing", T<int>
        ]

    let EnhancedAnimation =
        Pattern.Config "EnhancedAnimation" {
            Required = []
            Optional =
                [
                    "animateRotate", T<bool>
                    "animateScale", T<bool>
                ]
        }
        |=> Inherits Animation

    let PolarAreaChartOptions =
        Pattern.Config "PolarAreaChartOptions" {
            Required = []
            Optional =
                [
                    "startAngle", T<int> + T<float>
                    "spacing", T<int>
                ]
        }
        |=> Inherits Options

    let PieChartDataSet =
        DataSetClass "PieChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'pie'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "borderAlign", T<string>
            "borderColor", T<string> + !| T<string>
            "borderDash", T<float []>
            "borderDashOffset", T<float>
            "borderJoinStyle", JoinStyle.Type
            "borderRadius", T<int> + T<obj>
            "borderWidth", T<int>
            "circular", T<bool>
            "circumference", T<int>
            "clip", T<int> + T<obj>
            "data", T<int []> + T<float []>
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderDash", T<float []>
            "hoverBorderDashOffset", T<float>
            "hoverBorderWidth", T<int>
            "hoverOffset", T<int>
            "offset", T<int>
            "rotation", T<int>
            "spacing", T<int>
            "weight", T<int>
        ]

    let DoughnutChartDataSet =
        DataSetClass "DoughnutChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'doughnut'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "borderAlign", T<string>
            "borderColor", T<string> + !| T<string>
            "borderDash", T<float []>
            "borderDashOffset", T<float>
            "borderJoinStyle", JoinStyle.Type
            "borderRadius", T<int> + T<obj>
            "borderWidth", T<int>
            "circular", T<bool>
            "circumference", T<int>
            "clip", T<int> + T<obj>
            "data", T<int []> + T<float []>
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderDash", T<float []>
            "hoverBorderDashOffset", T<float>
            "hoverBorderWidth", T<int>
            "hoverOffset", T<int>
            "offset", T<int>
            "rotation", T<int>
            "spacing", T<int>
            "weight", T<int>
        ]

    let PieDoughnutChartOptions =
        Pattern.Config "PieDoughnutChartOptions" {
            Required = []
            Optional =
                [
                    // A number of pixels, or a percentage string such as "50%".
                    "cutout", T<int> + T<string>
                    "radius", T<int> + T<string>
                    "rotation", T<float>
                    "circumference", T<float>
                    "offset", T<int>
                    "spacing", T<int>
                ]
        }
        |=> Inherits Options

    let BubbleDataObject =
        Pattern.Config "BubbleDataObject" {
            Required =
                [
                    "x", T<float>
                    "y", T<float>
                    "r", T<int>
                ]
            Optional = []
        }

    let BubbleChartDataSet =
        DataSetClass "BubbleChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'bubble'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "borderColor", T<string> + !| T<string>
            "borderWidth", T<int>
            "clip", T<int> + T<obj>
            "data", !| BubbleDataObject.Type
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderWidth", T<int>
            "hoverRadius", T<int>
            "hitRadius",T<int>
            "pointStyle", PointStyle.Type // + Image
            "rotation", T<int>
            "radius", T<int>
        ]

    let ScatterChartDataSet =
        DataSetClass "ScatterChartDataSet"
        |=> Inherits ADataSet
        |+> Static [
            Constructor T<unit>
            |> WithInline "{type:'scatter'}"
        ]
        |+> Pattern.OptionalFields [
            "backgroundColor", T<string> + !| T<string>
            "borderCapStyle", T<string>
            "borderColor", T<string> + !| T<string>
            "borderDash", T<float []>
            "borderDashOffset", T<float>
            "borderJoinStyle", T<string>
            "borderWidth", T<int>
            "clip", T<int> + T<obj>
            "cubicInterpolationMode", T<string>
            "data", !| ScatterDataObject.Type
            "fill", T<bool> + Fill.Type
            "hoverBackgroundColor", T<string> + !| T<string>
            "hoverBorderCapStyle", T<string>
            "hoverBorderColor", T<string> + !| T<string>
            "hoverBorderDash", T<int []>
            "hoverBorderDashOffset", T<int>
            "hoverBorderJoinStyle", T<string>
            "hoverBorderWidth", T<int>
            "indexAxis", T<string>
            "pointBackgroundColor", T<string> + !| T<string>
            "pointBorderColor", T<string> + !| T<string>
            "pointBorderWidth", T<int>
            "pointHitRadius", T<int>
            "pointHoverBackgroundColor", T<string> + !| T<string>
            "pointHoverBorderColor", T<string> + !| T<string>
            "pointHoverBorderWidth", T<int>
            "pointHoverRadius", T<int>
            "pointRadius", T<int>
            "pointRotation", T<int>
            "pointStyle", PointStyle.Type // + Image
            "segment", T<obj>
            "showLine", T<bool>
            "spanGaps", T<bool>
            "stack", T<string>
            "stepped", T<bool> + T<string>
            "tension", T<float>
            "xAxisID", T<string>
            "yAxisID", T<string>
        ]

    /// What `chart.getDatasetMeta(i)` returns.
    let ChartMeta =
        Class "ChartMeta"
        |+> Instance [
            "type" =? T<string>
            "label" =? T<string>
            "index" =? T<int>
            "order" =? T<int>
            "hidden" =@ T<bool>
            "visible" =? T<bool>
            "stack" =? T<string>
            "indexAxis" =? T<string>
            "xAxisID" =? T<string>
            "yAxisID" =? T<string>
            "data" =? T<obj []>
            "dataset" =? ADataSet
            "controller" =? T<obj>
        ]

    let Chart =
        let Context = (T<Dom.Element> + T<string> + T<CanvasRenderingContext2D>)?item
        ChartClass
        |+> Static [
            // an element from WebSharper.UI is typed as Dom.Element, chart.js declares this argument as a canvas
            Constructor (Context * ChartCreate?config)
            |> Import "Chart" "chart.js/auto"
            |> WithInline "new $import($item as any, $config)"
            "defaults" =? Options
            "overrides" =? T<obj>
            "instances" =? T<obj>
            "registry" =? T<obj>
            "version" =? T<string>
            "getChart" => (T<Dom.Element> + T<string> + T<CanvasRenderingContext2D>)?key ^-> TSelf
            "register" => !+ T<obj> ^-> T<unit>
            "unregister" => !+ T<obj> ^-> T<unit>
        ]
        |+> Instance [
            "id" =? T<string>
            "canvas" =? T<HTMLCanvasElement>
            "ctx" =? T<CanvasRenderingContext2D>
            "config" =? ChartCreate
            "data" =@ ChartData
            "options" =@ Options
            "width" =? T<float>
            "height" =? T<float>
            "aspectRatio" =? T<float>
            "currentDevicePixelRatio" =? T<float>
            "chartArea" =? ChartArea
            "scales" =? T<obj>
            "attached" =? T<bool>
            "legend" =? LegendElement
            "tooltip" =? TooltipModel

            "destroy" => T<unit> ^-> T<unit>
            "update" => T<unit> ^-> T<unit>
            "update" => UpdateMode?mode ^-> T<unit>
            "reset" => T<unit> ^-> T<unit>
            "render" => T<unit> ^-> T<unit>
            "draw" => T<unit> ^-> T<unit>
            "stop" => T<unit> ^-> TSelf
            "clear" => T<unit> ^-> TSelf
            "resize" => T<unit> ^-> T<unit>
            "resize" => T<int>?width * T<int>?height ^-> T<unit>
            "toBase64Image" => T<unit> ^-> T<string>
            "toBase64Image" => T<string>?``type`` * !? T<float>?quality ^-> T<string>
            "getElementsAtEventForMode" =>
                T<Dom.Event> * InteractionMode.Type * Interaction.Type * T<bool> ^-> !| ActiveElement
            "getDatasetMeta" => T<int> ^-> ChartMeta
            "getSortedVisibleDatasetMetas" => T<unit> ^-> !| ChartMeta
            "getVisibleDatasetCount" => T<unit> ^-> T<int>
            "isDatasetVisible" => T<int>?datasetIndex ^-> T<bool>
            "setDatasetVisibility" => T<int>?datasetIndex * T<bool>?visible ^-> T<unit>
            "toggleDataVisibility" => T<int>?index ^-> T<unit>
            "getDataVisibility" => T<int>?index ^-> T<bool>
            "hide" => T<int>?datasetIndex * !? T<int>?dataIndex ^-> T<unit>
            "show" => T<int>?datasetIndex * !? T<int>?dataIndex ^-> T<unit>
            "getActiveElements" => T<unit> ^-> !| ActiveElement
            "setActiveElements" => (!| ActiveDataPoint)?active ^-> T<unit>
            "isPluginEnabled" => T<string>?pluginId ^-> T<bool>
            "bindEvents" => T<unit> ^-> T<unit>
            "unbindEvents" => T<unit> ^-> T<unit>
        ]

    let Assembly =
        Assembly [
            Namespace "WebSharper.ChartJs" [
                Font
                PositionString
                ChartData
                ActiveElement
                PaddingDirections
                PaddingXY
                LayoutConfig
                TitleConfig
                LegendItem
                LegendLabelConfig
                LegendConfig
                Easing
                InteractionMode
                TooltipItem
                TooltipCallbacks
                TooltipConfig
                AnimationCallbackObj
                Animation
                ArcConfig
                PointConfig
                LineConfig
                ElementConfig
                Options
                LineChartDataSet
                BarChartDataSet
                PieChartDataSet
                DoughnutChartDataSet
                RadarChartDataSet
                PolarAreaChartDataSet
                BubbleDataObject
                BubbleChartDataSet
                ChartCreate
                Chart
                BarChartXAxes
                BarChartYAxes
                RadarChartOptions
                PolarAreaChartOptions
                PieDoughnutChartOptions
                EnhancedAnimation
                Scale
                TickConfig
                ScaleType
                ADataSet
                LabelColor
                Fill
                ScatterChartDataSet
                PointStyle
                AlignString
                TooltipYAlign
                TooltipXAlign
                TooltipTextAlign
                Event
                LegendTitleConfig
                TitlePosition
                BarConfig
                TooltipPosition
                TooltipModes
                TickSource
                CrossAlign
                PointLabel
                AngleLine
                ScaleTime
                TimeUnit
                ScaleAdapter
                ScaleTitle
                ScaleAxis
                ScalePosition
                ScaleBound
                ScaleGrid
                Decimation
                DecimationAlgorithm
                TickMajor
                ChartType
                Plugin
                Transition
                Interaction
                Axis
                JoinStyle
                Anim
                Animations
                FontStyle
                ScatterDataObject
                CartesianAxis
                CategoryAxis
                LinearAxis
                LogarithmicAxis
                TimeAxis
                TimeSeriesAxis
                AxisPosition
                Context
                UpdateMode
                ActiveDataPoint
                ChartArea
                ChartSize
                ChartEvent
                ArcBorderAlign
                Tick
                ScaleBorder
                LegendElement
                LabelPointStyle
                TooltipModel
                TooltipContext
                ColorsConfig
                FillerDrawTime
                FillerConfig
                ChartMeta
                CartesianTick
                LinearTick
                TimeTick
                LinearRadialTick
                LinearRadialAxis
                DisplayFormat
            ]
        ]

[<Sealed>]
type Extension () =
    interface IExtension with
        member x.Assembly =
            Definition.Assembly

[<assembly: Extension(typeof<Extension>)>]
do ()
