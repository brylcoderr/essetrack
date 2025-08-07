using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using System.Windows.Navigation;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Front_essetrack.Views
{
    public partial class DrawingPage : Page
    {
        private string _htmlContent = @"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Drawing Tool</title>
    <style>
        body, html {
            margin: 0;
            padding: 0;
            width: 100%;
            height: 100%;
            font-family: Arial, sans-serif;
            overflow: hidden;
        }
        #app-container {
            display: flex;
            height: 100vh;
        }
        #sidebar {
            width: 250px;
            background-color: #f8f9fa;
            border-right: 1px solid #e5e7eb;
            padding: 20px 15px;
            display: flex;
            flex-direction: column;
            gap: 20px;
            overflow-y: auto;
        }
        #canvas-container {
            flex: 1;
            position: relative;
            overflow: hidden;
            background-color: white;
        }
        .section {
            margin-bottom: 15px;
        }
        .section-title {
            font-weight: 600;
            font-size: 14px;
            color: #374151;
            margin-bottom: 8px;
        }
        .grid-buttons {
            display: flex;
            gap: 5px;
        }
        .grid-btn {
            border: 1px solid #e5e7eb;
            background-color: white;
            border-radius: 4px;
            width: 36px;
            height: 36px;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
        }
        .grid-btn:first-child {
            background-color: #e0e7ff;
            border-color: #818cf8;
        }
        .dimensions {
            display: flex;
            gap: 10px;
            align-items: center;
        }
        .dimension-input {
            max-width: 75px;
            height: 30px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            padding: 0 8px;
        }
        .tool-btns {
            display: flex;
            flex-wrap: wrap;
            gap: 5px;
        }
        .tool-btn {
            border: 1px solid #e5e7eb;
            background-color: white;
            border-radius: 4px;
            width: 36px;
            height: 36px;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
        }
        .color-size-container {
            display: flex;
            flex-direction: column;
            gap: 10px;
        }
        .color-picker {
            width: 100%;
            height: 30px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            padding: 0;
        }
        .size-select {
            width: 100%;
            height: 30px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            padding: 0 8px;
        }
        .shapes-container {
            display: flex;
            flex-direction: column;
            gap: 8px;
        }
        .shape-checkbox {
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .preset-btn {
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 8px 12px;
            background-color: white;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            font-size: 14px;
            cursor: pointer;
            margin-bottom: 8px;
        }
        .preset-btn:hover {
            background-color: #f9fafb;
        }
        .shape-options {
            position: absolute;
            top: 20px;
            right: 20px;
            display: flex;
            gap: 10px;
            background-color: white;
            border-radius: 20px;
            padding: 5px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }
        .option-btn {
            border: none;
            background-color: transparent;
            border-radius: 15px;
            padding: 5px 15px;
            cursor: pointer;
            font-size: 14px;
        }
        .option-btn.active {
            background-color: #3b82f6;
            color: white;
        }
        .grid-toggle {
            position: absolute;
            bottom: 20px;
            right: 20px;
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 6px 12px;
            background-color: white;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            font-size: 14px;
            cursor: pointer;
        }
        #drawing-canvas {
            position: absolute;
            top: 0;
            left: 0;
            touch-action: none;
        }
    </style>
</head>
<body>
    <div id='app-container'>
        <div id='sidebar'>
            <div class='section'>
                <div class='section-title'>Grids</div>
                <div class='grid-buttons'>
                    <button class='grid-btn' title='Square Grid' id='square-grid'>
                        <svg width='20' height='20' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                            <rect x='3' y='3' width='18' height='18' rx='0' />
                            <line x1='3' y1='9' x2='21' y2='9' />
                            <line x1='3' y1='15' x2='21' y2='15' />
                            <line x1='9' y1='3' x2='9' y2='21' />
                            <line x1='15' y1='3' x2='15' y2='21' />
                        </svg>
                    </button>
                    <button class='grid-btn' title='Dot Grid' id='dot-grid'>
                        <svg width='20' height='20' viewBox='0 0 24 24' fill='none'>
                            <circle cx='6' cy='6' r='2' fill='currentColor' />
                            <circle cx='12' cy='6' r='2' fill='currentColor' />
                            <circle cx='18' cy='6' r='2' fill='currentColor' />
                            <circle cx='6' cy='12' r='2' fill='currentColor' />
                            <circle cx='12' cy='12' r='2' fill='currentColor' />
                            <circle cx='18' cy='12' r='2' fill='currentColor' />
                            <circle cx='6' cy='18' r='2' fill='currentColor' />
                            <circle cx='12' cy='18' r='2' fill='currentColor' />
                            <circle cx='18' cy='18' r='2' fill='currentColor' />
                        </svg>
                    </button>
                    <button class='grid-btn' title='Isometric Grid' id='iso-grid'>
                        <svg width='20' height='20' viewBox='0 0 24 24' stroke='currentColor' stroke-width='1' fill='none'>
                            <path d='M2 12 L12 4 L22 12 L12 20 Z' />
                            <path d='M7 9 L17 17' />
                            <path d='M7 15 L17 7' />
                        </svg>
                    </button>
                </div>
            </div>
            
            <div class='section'>
                <div class='section-title'>Dimensions</div>
                <div class='dimensions'>
                    <label>W</label>
                    <input type='number' value='100' min='10' max='500' class='dimension-input' id='width-input'>
                    <label>H</label>
                    <input type='number' value='100' min='10' max='500' class='dimension-input' id='height-input'>
                </div>
                <div class='tool-btns' style='margin-top: 10px;'>
                    <button class='tool-btn' title='Select'>
                        <svg width='16' height='16' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                            <path d='M4 4L9 9M9 9V4M9 9H4' />
                            <path d='M20 4L15 9M15 9V4M15 9H20' />
                            <path d='M4 20L9 15M9 15V20M9 15H4' />
                            <path d='M20 20L15 15M15 15V20M15 15H20' />
                        </svg>
                    </button>
                    <button class='tool-btn' title='Draw' id='draw-tool'>
                        <svg width='16' height='16' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                            <path d='M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25z'/>
                            <path d='M20.71 7.04c.39-.39.39-1.02 0-1.41l-2.34-2.34c-.39-.39-1.02-.39-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z'/>
                        </svg>
                    </button>
                    <button class='tool-btn' title='Cut'>
                        <svg width='16' height='16' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                            <circle cx='6' cy='6' r='3' />
                            <circle cx='18' cy='18' r='3' />
                            <line x1='20' y1='4' x2='8.5' y2='15.5' />
                            <line x1='4' y1='20' x2='15.5' y2='8.5' />
                        </svg>
                    </button>
                    <button class='tool-btn' title='Undo' id='undo-btn'>
                        <svg width='16' height='16' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                            <path d='M9 14l-4-4 4-4' />
                            <path d='M5 10h11a4 4 0 0 1 0 8h-1' />
                        </svg>
                    </button>
                    <button class='tool-btn' title='Redo' id='redo-btn'>
                        <svg width='16' height='16' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                            <path d='M15 14l4-4-4-4' />
                            <path d='M19 10H8a4 4 0 0 0 0 8h1' />
                        </svg>
                    </button>
                </div>
            </div>
            
            <div class='section'>
                <div class='section-title'>Color & Size</div>
                <div class='color-size-container'>
                    <select class='size-select' id='stroke-width'>
                        <option value='1'>1px</option>
                        <option value='2'>2px</option>
                        <option value='3' selected>3px</option>
                        <option value='5'>5px</option>
                        <option value='8'>8px</option>
                        <option value='13'>13px</option>
                    </select>
                    <input type='color' value='#4ade80' class='color-picker' id='stroke-color'>
                </div>
            </div>
            
            <div class='section'>
                <div class='section-title'>General Shapes</div>
                <div class='shapes-container'>
                    <label class='shape-checkbox'>
                        <input type='checkbox' checked id='draw-rectangle'> Rectangle
                    </label>
                    <label class='shape-checkbox'>
                        <input type='checkbox' checked id='draw-line'> Line
                    </label>
                    <label class='shape-checkbox'>
                        <input type='checkbox' id='draw-ellipse'> Ellipse
                    </label>
                    <label class='shape-checkbox'>
                        <input type='checkbox' id='draw-dotted-line'> Dotted line
                    </label>
                    <label class='shape-checkbox'>
                        <input type='checkbox' id='draw-polygon'> Polygon
                    </label>
                    <label class='shape-checkbox'>
                        <input type='checkbox' id='draw-dashed-line'> Dashed line
                    </label>
                </div>
            </div>
            
            <div class='section'>
                <button class='preset-btn' id='pressure-vessel-btn'>
                    <svg width='14' height='14' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                        <rect x='3' y='6' width='18' height='12' rx='2' />
                        <path d='M3 10h18' />
                        <path d='M7 14h.01' />
                        <path d='M11 14h.01' />
                        <path d='M15 14h.01' />
                    </svg>
                    + Pressure Vessel
                </button>
                
                <button class='preset-btn' id='khalid-test-btn'>
                    <svg width='14' height='14' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                        <polyline points='22 12 16 12 14 15 10 15 8 12 2 12' />
                        <path d='M5.5 8.5L2 12l3.5 3.5' />
                        <path d='M18.5 8.5L22 12l-3.5 3.5' />
                    </svg>
                    + Khalid test
                </button>
                
                <button class='preset-btn' id='khalid-jan-btn'>
                    <svg width='14' height='14' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                        <circle cx='12' cy='12' r='10' />
                        <path d='M12 2v10l4 4' />
                    </svg>
                    + Khalid - Jan 11 test
                </button>
            </div>
        </div>
        
        <div id='canvas-container'>
            <canvas id='drawing-canvas'></canvas>
            
            <div class='shape-options'>
                <button class='option-btn active' id='structure-btn'>Structure</button>
                <button class='option-btn' id='style-btn'>Style</button>
                <button class='option-btn' id='extra-btn'>Extra</button>
            </div>
            
            <button class='grid-toggle' id='grid-toggle'>
                <svg width='14' height='14' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                    <rect x='3' y='3' width='18' height='18' rx='0' />
                    <line x1='3' y1='9' x2='21' y2='9' />
                    <line x1='3' y1='15' x2='21' y2='15' />
                    <line x1='9' y1='3' x2='9' y2='21' />
                    <line x1='15' y1='3' x2='15' y2='21' />
                </svg>
                Grid
            </button>
        </div>
    </div>
    
    <script>
        document.addEventListener('DOMContentLoaded', function() {
            // Canvas setup
            const canvas = document.getElementById('drawing-canvas');
            const ctx = canvas.getContext('2d');
            const container = document.getElementById('canvas-container');
            
            // Get UI elements
            const gridButtons = document.querySelectorAll('.grid-btn');
            const squareGridBtn = document.getElementById('square-grid');
            const dotGridBtn = document.getElementById('dot-grid');
            const isoGridBtn = document.getElementById('iso-grid');
            const widthInput = document.getElementById('width-input');
            const heightInput = document.getElementById('height-input');
            const strokeWidthSelect = document.getElementById('stroke-width');
            const strokeColorInput = document.getElementById('stroke-color');
            const drawTool = document.getElementById('draw-tool');
            const undoBtn = document.getElementById('undo-btn');
            const redoBtn = document.getElementById('redo-btn');
            const gridToggle = document.getElementById('grid-toggle');
            
            // Style options buttons
            const structureBtn = document.getElementById('structure-btn');
            const styleBtn = document.getElementById('style-btn');
            const extraBtn = document.getElementById('extra-btn');
            
            // Shape checkboxes
            const rectangleCheck = document.getElementById('draw-rectangle');
            const lineCheck = document.getElementById('draw-line');
            const ellipseCheck = document.getElementById('draw-ellipse');
            const dottedLineCheck = document.getElementById('draw-dotted-line');
            const polygonCheck = document.getElementById('draw-polygon');
            const dashedLineCheck = document.getElementById('draw-dashed-line');
            
            // Drawing variables
            let isDrawing = false;
            let lastX = 0;
            let lastY = 0;
            let startX = 0;
            let startY = 0;
            let strokeColor = '#4ade80';
            let strokeWidth = 3;
            let currentTool = 'pencil';
            let currentShape = 'line';
            let currentGridType = 'iso';  // Default to isometric grid
            let showGrid = true;
            let paths = [];  // Store all drawing paths
            let currentPath = [];
            let redoPaths = [];
            let shapeInProgress = null;
            
            // Canvas dimensions
            let userCanvasWidth = 100;  // Default values
            let userCanvasHeight = 100;
            
            // Set initial active grid button
            gridButtons.forEach(btn => {
                btn.classList.remove('active');
            });
            isoGridBtn.classList.add('active');
            
            // Style options buttons
            structureBtn.addEventListener('click', function() {
                document.querySelectorAll('.option-btn').forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');
                // Ajout de code fonctionnel pour l'option Structure
                currentTool = 'structure';
                console.log('Structure mode activated');
            });
            
            styleBtn.addEventListener('click', function() {
                document.querySelectorAll('.option-btn').forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');
                // Ajout de code fonctionnel pour l'option Style
                currentTool = 'style';
                console.log('Style mode activated');
            });
            
            extraBtn.addEventListener('click', function() {
                document.querySelectorAll('.option-btn').forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');
                // Ajout de code fonctionnel pour l'option Extra
                currentTool = 'extra';
                console.log('Extra mode activated');
            });
            
            // Grid button event listeners
            squareGridBtn.addEventListener('click', function() {
                gridButtons.forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');
                currentGridType = 'square';
                drawGrid();
            });
            
            dotGridBtn.addEventListener('click', function() {
                gridButtons.forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');
                currentGridType = 'dot';
                drawGrid();
            });
            
            isoGridBtn.addEventListener('click', function() {
                gridButtons.forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');
                currentGridType = 'iso';
                drawGrid();
            });
            
            // Dimension inputs - Fix to properly update canvas dimensions
            widthInput.addEventListener('input', function() {
                userCanvasWidth = parseInt(this.value) || 100;  // Fallback to 100 if NaN
                updateCanvasDimensions();
            });
            
            heightInput.addEventListener('input', function() {
                userCanvasHeight = parseInt(this.value) || 100;  // Fallback to 100 if NaN
                updateCanvasDimensions();
            });
            
            // Function to update canvas dimensions based on user input
            function updateCanvasDimensions() {
                // Calculate scaling factor based on user dimensions
                const scaleX = userCanvasWidth / 100;  // Base scale is 100
                const scaleY = userCanvasHeight / 100;
                
                // Apply scaling to the canvas via CSS transform
                canvas.style.transform = `scale(${scaleX}, ${scaleY})`;
                canvas.style.transformOrigin = 'top left';
                
                // Redraw with updated dimensions
                clearCanvas();
                drawGrid();
                redrawPaths();
            }
            
            // Shape checkboxes
            rectangleCheck.addEventListener('change', function() {
                if (this.checked) {
                    currentShape = 'rectangle';
                    uncheckOtherShapes(this);
                }
            });
            
            lineCheck.addEventListener('change', function() {
                if (this.checked) {
                    currentShape = 'line';
                    uncheckOtherShapes(this);
                }
            });
            
            ellipseCheck.addEventListener('change', function() {
                if (this.checked) {
                    currentShape = 'ellipse';
                    uncheckOtherShapes(this);
                }
            });
            
            dottedLineCheck.addEventListener('change', function() {
                if (this.checked) {
                    currentShape = 'dotted-line';
                    uncheckOtherShapes(this);
                }
            });
            
            polygonCheck.addEventListener('change', function() {
                if (this.checked) {
                    currentShape = 'polygon';
                    uncheckOtherShapes(this);
                }
            });
            
            dashedLineCheck.addEventListener('change', function() {
                if (this.checked) {
                    currentShape = 'dashed-line';
                    uncheckOtherShapes(this);
                }
            });
            
            function uncheckOtherShapes(currentCheckbox) {
                const checkboxes = [
                    rectangleCheck, 
                    lineCheck, 
                    ellipseCheck, 
                    dottedLineCheck, 
                    polygonCheck, 
                    dashedLineCheck
                ];
                
                checkboxes.forEach(checkbox => {
                    if (checkbox !== currentCheckbox) {
                        checkbox.checked = false;
                    }
                });
            }
            
            // Tool event listeners
            strokeWidthSelect.addEventListener('change', function() {
                strokeWidth = parseInt(this.value);
            });
            
            strokeColorInput.addEventListener('input', function() {
                strokeColor = this.value;
            });
            
            // Undo/Redo buttons
            undoBtn.addEventListener('click', function() {
                if (paths.length > 0) {
                    redoPaths.push(paths.pop());
                    clearCanvas();
                    drawGrid();
                    redrawPaths();
                }
            });
            
            redoBtn.addEventListener('click', function() {
                if (redoPaths.length > 0) {
                    paths.push(redoPaths.pop());
                    clearCanvas();
                    drawGrid();
                    redrawPaths();
                }
            });
            
            // Grid toggle
            gridToggle.addEventListener('click', function() {
                showGrid = !showGrid;
                clearCanvas();
                if (showGrid) {
                    drawGrid();
                }
                redrawPaths();
            });
            
            // Update canvas dimensions
            function updateCanvas() {
                resizeCanvas();
            }
            
            // Resize canvas
            function resizeCanvas() {
                canvas.width = container.clientWidth;
                canvas.height = container.clientHeight;
                clearCanvas();
                drawGrid();
                redrawPaths();
            }
            
            // Clear canvas
            function clearCanvas() {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
            
            // Draw grid based on type
            function drawGrid() {
                if (!showGrid) return;
                
                ctx.strokeStyle = 'rgba(59, 130, 246, 0.3)';
                ctx.lineWidth = 0.5;
                
                if (currentGridType === 'square') {
                    // Draw square grid
                    const gridSize = 20;
                    
                    for (let x = 0; x <= canvas.width; x += gridSize) {
                        ctx.beginPath();
                        ctx.moveTo(x, 0);
                        ctx.lineTo(x, canvas.height);
                        ctx.stroke();
                    }
                    
                    for (let y = 0; y <= canvas.height; y += gridSize) {
                        ctx.beginPath();
                        ctx.moveTo(0, y);
                        ctx.lineTo(canvas.width, y);
                        ctx.stroke();
                    }
                } else if (currentGridType === 'dot') {
                    // Draw dot grid
                    const gridSize = 20;
                    
                    for (let x = gridSize; x < canvas.width; x += gridSize) {
                        for (let y = gridSize; y < canvas.height; y += gridSize) {
                            ctx.beginPath();
                            ctx.arc(x, y, 1, 0, Math.PI * 2);
                            ctx.fill();
                        }
                    }
                } else if (currentGridType === 'iso') {
                    // Draw isometric grid (60° angles)
                    const gridSize = 20;
                    const height = Math.sqrt(3) * gridSize / 2;
                    
                    // Horizontal lines
                    for (let y = -canvas.width; y <= canvas.height + canvas.width; y += height) {
                        ctx.beginPath();
                        ctx.moveTo(0, y);
                        ctx.lineTo(canvas.width, y + canvas.width * Math.tan(Math.PI/6));
                        ctx.stroke();
                        
                        ctx.beginPath();
                        ctx.moveTo(0, y);
                        ctx.lineTo(canvas.width, y - canvas.width * Math.tan(Math.PI/6));
                        ctx.stroke();
                    }
                    
                    // Vertical lines
                    for (let x = -canvas.height; x <= canvas.width + canvas.height; x += gridSize) {
                        ctx.beginPath();
                        ctx.moveTo(x, 0);
                        ctx.lineTo(x, canvas.height);
                        ctx.stroke();
                    }
                }
            }
            
            // Start drawing
            function startDrawing(e) {
                isDrawing = true;
                
                const rect = canvas.getBoundingClientRect();
                startX = e.clientX - rect.left;
                startY = e.clientY - rect.top;
                lastX = startX;
                lastY = startY;
                
                // Initialize the current path based on the selected shape
                if (currentShape === 'line' || currentShape === 'dotted-line' || currentShape === 'dashed-line') {
                    currentPath = [{
                        x: startX,
                        y: startY,
                        color: strokeColor,
                        width: strokeWidth,
                        type: 'start',
                        shape: currentShape
                    }];
                } else if (currentShape === 'rectangle' || currentShape === 'ellipse') {
                    shapeInProgress = {
                        type: currentShape,
                        x: startX,
                        y: startY,
                        width: 0,
                        height: 0,
                        color: strokeColor,
                        lineWidth: strokeWidth
                    };
                } else if (currentShape === 'polygon') {
                    if (!currentPath.length) {
                        currentPath = [{
                            x: startX,
                            y: startY,
                            color: strokeColor,
                            width: strokeWidth,
                            type: 'start',
                            shape: 'polygon'
                        }];
                    } else {
                        currentPath.push({
                            x: startX,
                            y: startY,
                            color: strokeColor,
                            width: strokeWidth,
                            type: 'line',
                            shape: 'polygon'
                        });
                        
                        // Check if we're closing the polygon
                        const firstPoint = currentPath[0];
                        const distance = Math.sqrt(
                            Math.pow(startX - firstPoint.x, 2) + 
                            Math.pow(startY - firstPoint.y, 2)
                        );
                        
                        if (currentPath.length > 2 && distance < 20) {
                            // Close polygon
                            currentPath.push({
                                x: firstPoint.x,
                                y: firstPoint.y,
                                color: strokeColor,
                                width: strokeWidth,
                                type: 'close',
                                shape: 'polygon'
                            });
                            
                            paths.push([...currentPath]);
                            currentPath = [];
                            isDrawing = false;
                            return;
                        }
                        
                        redrawPaths();
                        drawCurrentPath();
                        isDrawing = false;
                        return;
                    }
                }
                
                // Clear redo paths when starting a new drawing
                redoPaths = [];
            }
            
            // Draw
            function draw(e) {
                if (!isDrawing) return;
                
                const rect = canvas.getBoundingClientRect();
                const currentX = e.clientX - rect.left;
                const currentY = e.clientY - rect.top;
                
                clearCanvas();
                drawGrid();
                redrawPaths();
                
                // Draw based on the selected shape
                if (currentShape === 'line') {
                    drawLine(startX, startY, currentX, currentY);
                } else if (currentShape === 'dotted-line') {
                    drawDottedLine(startX, startY, currentX, currentY);
                } else if (currentShape === 'dashed-line') {
                    drawDashedLine(startX, startY, currentX, currentY);
                } else if (currentShape === 'rectangle') {
                    drawRectangle(startX, startY, currentX, currentY);
                } else if (currentShape === 'ellipse') {
                    drawEllipse(startX, startY, currentX, currentY);
                } else if (currentShape === 'polygon') {
                    drawPolygon();
                }
                
                lastX = currentX;
                lastY = currentY;
            }
            
            // Drawing functions for different shapes
            function drawLine(x1, y1, x2, y2) {
                ctx.strokeStyle = strokeColor;
                ctx.lineWidth = strokeWidth;
                ctx.lineCap = 'round';
                ctx.lineJoin = 'round';
                
                ctx.beginPath();
                ctx.moveTo(x1, y1);
                ctx.lineTo(x2, y2);
                ctx.stroke();
                
                // Update shape in progress
                shapeInProgress = {
                    type: 'line',
                    x1: x1,
                    y1: y1,
                    x2: x2,
                    y2: y2,
                    color: strokeColor,
                    width: strokeWidth
                };
            }
            
            function drawDottedLine(x1, y1, x2, y2) {
                ctx.strokeStyle = strokeColor;
                ctx.lineWidth = strokeWidth;
                ctx.lineCap = 'round';
                ctx.setLineDash([5, 10]);
                
                ctx.beginPath();
                ctx.moveTo(x1, y1);
                ctx.lineTo(x2, y2);
                ctx.stroke();
                ctx.setLineDash([]);
                
                // Update shape in progress
                shapeInProgress = {
                    type: 'dotted-line',
                    x1: x1,
                    y1: y1,
                    x2: x2,
                    y2: y2,
                    color: strokeColor,
                    width: strokeWidth
                };
            }
            
            function drawDashedLine(x1, y1, x2, y2) {
                ctx.strokeStyle = strokeColor;
                ctx.lineWidth = strokeWidth;
                ctx.lineCap = 'butt';
                ctx.setLineDash([15, 5]);
                
                ctx.beginPath();
                ctx.moveTo(x1, y1);
                ctx.lineTo(x2, y2);
                ctx.stroke();
                ctx.setLineDash([]);
                
                // Update shape in progress
                shapeInProgress = {
                    type: 'dashed-line',
                    x1: x1,
                    y1: y1,
                    x2: x2,
                    y2: y2,
                    color: strokeColor,
                    width: strokeWidth
                };
            }
            
            function drawRectangle(x1, y1, x2, y2) {
                const width = x2 - x1;
                const height = y2 - y1;
                
                ctx.strokeStyle = strokeColor;
                ctx.lineWidth = strokeWidth;
                ctx.lineCap = 'butt';
                ctx.lineJoin = 'miter';
                
                ctx.beginPath();
                ctx.rect(x1, y1, width, height);
                ctx.stroke();
                
                // Update shape in progress
                shapeInProgress = {
                    type: 'rectangle',
                    x: x1,
                    y: y1,
                    width: width,
                    height: height,
                    color: strokeColor,
                    lineWidth: strokeWidth
                };
            }
            
            function drawEllipse(x1, y1, x2, y2) {
                const centerX = (x1 + x2) / 2;
                const centerY = (y1 + y2) / 2;
                const radiusX = Math.abs(x2 - x1) / 2;
                const radiusY = Math.abs(y2 - y1) / 2;
                
                ctx.strokeStyle = strokeColor;
                ctx.lineWidth = strokeWidth;
                
                ctx.beginPath();
                ctx.ellipse(centerX, centerY, radiusX, radiusY, 0, 0, 2 * Math.PI);
                ctx.stroke();
                
                // Update shape in progress
                shapeInProgress = {
                    type: 'ellipse',
                    centerX: centerX,
                    centerY: centerY,
                    radiusX: radiusX,
                    radiusY: radiusY,
                    color: strokeColor,
                    lineWidth: strokeWidth
                };
            }
            
            function drawPolygon() {
                if (currentPath.length < 2) return;
                
                ctx.strokeStyle = strokeColor;
                ctx.lineWidth = strokeWidth;
                ctx.lineCap = 'round';
                ctx.lineJoin = 'round';
                
                ctx.beginPath();
                ctx.moveTo(currentPath[0].x, currentPath[0].y);
                
                for (let i = 1; i < currentPath.length; i++) {
                    ctx.lineTo(currentPath[i].x, currentPath[i].y);
                }
                
                ctx.stroke();
            }
            
            function drawCurrentPath() {
                if (currentPath.length < 2) return;
                
                const firstPoint = currentPath[0];
                ctx.strokeStyle = firstPoint.color;
                ctx.lineWidth = firstPoint.width;
                ctx.lineCap = 'round';
                ctx.lineJoin = 'round';
                
                ctx.beginPath();
                ctx.moveTo(firstPoint.x, firstPoint.y);
                
                for (let i = 1; i < currentPath.length; i++) {
                    ctx.lineTo(currentPath[i].x, currentPath[i].y);
                }
                
                if (firstPoint.shape === 'polygon' && currentPath.length > 2 && 
                    currentPath[currentPath.length - 1].type === 'close') {
                    ctx.closePath();
                }
                
                ctx.stroke();
            }
            
            // Stop drawing
            function stopDrawing() {
                if (!isDrawing) return;
                
                isDrawing = false;
                
                // Add the shape to paths array based on type
                if (currentShape === 'line' || currentShape === 'dotted-line' || currentShape === 'dashed-line') {
                    currentPath.push({
                        x: lastX,
                        y: lastY,
                        color: strokeColor,
                        width: strokeWidth,
                        type: 'end',
                        shape: currentShape
                    });
                    
                    if (currentPath.length > 1) {
                        paths.push([...currentPath]);
                    }
                    currentPath = [];
                } else if (currentShape === 'rectangle' || currentShape === 'ellipse') {
                    if (shapeInProgress) {
                        paths.push(shapeInProgress);
                        shapeInProgress = null;
                    }
                }
                
                // For polygon, we continue adding points on click, no need to clear currentPath
            }
            
            // Redraw all paths
            function redrawPaths() {
                // Redraw line-based paths
                paths.forEach(path => {
                    if (Array.isArray(path)) {
                        // Handle line/polygon paths
                        if (path.length < 2) return;
                        
                        const firstPoint = path[0];
                        ctx.strokeStyle = firstPoint.color;
                        ctx.lineWidth = firstPoint.width;
                        ctx.lineCap = 'round';
                        ctx.lineJoin = 'round';
                        
                        if (firstPoint.shape === 'dotted-line') {
                            ctx.setLineDash([5, 10]);
                        } else if (firstPoint.shape === 'dashed-line') {
                            ctx.setLineDash([15, 5]);
                        } else {
                            ctx.setLineDash([]);
                        }
                        
                        ctx.beginPath();
                        ctx.moveTo(firstPoint.x, firstPoint.y);
                        
                        for (let i = 1; i < path.length; i++) {
                            ctx.lineTo(path[i].x, path[i].y);
                        }
                        
                        if (firstPoint.shape === 'polygon' && path.length > 2 && 
                            path[path.length - 1].type === 'close') {
                            ctx.closePath();
                        }
                        
                        ctx.stroke();
                        ctx.setLineDash([]);
                    } else {
                        // Handle shape objects (rectangle, ellipse)
                        ctx.strokeStyle = path.color;
                        ctx.lineWidth = path.lineWidth;
                        
                        if (path.type === 'rectangle') {
                            ctx.beginPath();
                            ctx.rect(path.x, path.y, path.width, path.height);
                            ctx.stroke();
                        } else if (path.type === 'ellipse') {
                            ctx.beginPath();
                            ctx.ellipse(path.centerX, path.centerY, path.radiusX, path.radiusY, 0, 0, 2 * Math.PI);
                            ctx.stroke();
                        } else if (path.type === 'line') {
                            ctx.beginPath();
                            ctx.moveTo(path.x1, path.y1);
                            ctx.lineTo(path.x2, path.y2);
                            ctx.stroke();
                        } else if (path.type === 'dotted-line') {
                            ctx.setLineDash([5, 10]);
                            ctx.beginPath();
                            ctx.moveTo(path.x1, path.y1);
                            ctx.lineTo(path.x2, path.y2);
                            ctx.stroke();
                            ctx.setLineDash([]);
                        } else if (path.type === 'dashed-line') {
                            ctx.setLineDash([15, 5]);
                            ctx.beginPath();
                            ctx.moveTo(path.x1, path.y1);
                            ctx.lineTo(path.x2, path.y2);
                            ctx.stroke();
                            ctx.setLineDash([]);
                        }
                    }
                });
                
                // Draw current path for polygon if in progress
                drawCurrentPath();
            }
            
            // Event listeners
            canvas.addEventListener('mousedown', startDrawing);
            canvas.addEventListener('mousemove', draw);
            canvas.addEventListener('mouseup', stopDrawing);
            canvas.addEventListener('mouseout', stopDrawing);
            
            // Handle window resize
            window.addEventListener('resize', resizeCanvas);
            
            // Initial setup
            resizeCanvas();
        });
    </script>
</body>
</html>
";

        public DrawingPage()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            await drawingWebView.EnsureCoreWebView2Async();
            
            // Créer un fichier temporaire pour le HTML
            string tempHtmlPath = Path.Combine(Path.GetTempPath(), "drawingTool.html");
            File.WriteAllText(tempHtmlPath, _htmlContent);

            // Naviguer vers le fichier HTML
            drawingWebView.CoreWebView2.Navigate(new Uri(tempHtmlPath).AbsoluteUri);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
        }

        private void StartDrawingButton_Click(object sender, RoutedEventArgs e)
        {
            // Initialiser et afficher le canvas de dessin
            if (drawingWebView != null && drawingWebView.CoreWebView2 != null)
            {
                // Exécuter un script pour afficher l'interface de dessin
                drawingWebView.CoreWebView2.ExecuteScriptAsync("document.getElementById('app-container').style.display = 'flex';");
                
                // Masquer le bouton start drawing après avoir cliqué dessus
                if (sender is Button button)
                {
                    button.Visibility = Visibility.Collapsed;
                }
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Créer un fichier temporaire pour dessiner une image valide par défaut
                string tempFilePath = Path.Combine(Path.GetTempPath(), $"DefaultDrawing_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                
                try
                {
                    // Créer une image par défaut avec WPF
                    int width = 800;
                    int height = 600;
                    
                    // Créer un DrawingVisual pour dessiner
                    DrawingVisual drawingVisual = new DrawingVisual();
                    using (DrawingContext drawingContext = drawingVisual.RenderOpen())
                    {
                        // Dessiner un fond blanc
                        drawingContext.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
                        
                        // Dessiner un cadre gris
                        Pen borderPen = new Pen(Brushes.Gray, 2);
                        drawingContext.DrawRectangle(null, borderPen, new Rect(10, 10, width - 20, height - 20));
                        
                        // Dessiner un texte
                        FormattedText text = new FormattedText(
                            $"Dessin créé le {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                            System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface("Arial"),
                            14,
                            Brushes.Black,
                            VisualTreeHelper.GetDpi(drawingVisual).PixelsPerDip);
                        
                        drawingContext.DrawText(text, new Point(20, 20));
                    }
                    
                    // Convertir le DrawingVisual en RenderTargetBitmap
                    RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(
                        width, height, 96, 96, PixelFormats.Pbgra32);
                    renderTargetBitmap.Render(drawingVisual);
                    
                    // Créer un encoder PNG et sauvegarder l'image
                    PngBitmapEncoder pngEncoder = new PngBitmapEncoder();
                    pngEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
                    
                    using (FileStream fileStream = new FileStream(tempFilePath, FileMode.Create))
                    {
                        pngEncoder.Save(fileStream);
                    }
                    
                    // Créer un répertoire pour stocker les dessins
                    string drawingsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "EsseTrack", "Drawings");
                    Directory.CreateDirectory(drawingsDir);
                    
                    // Créer un nom de fichier unique
                    string fileName = $"Drawing_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    string filePath = Path.Combine(drawingsDir, fileName);
                    
                    // Copier le fichier temporaire vers l'emplacement permanent
                    File.Copy(tempFilePath, filePath, true);
                    
                    // Retourner à la page précédente avec le chemin de l'image
                    if (NavigationService?.CanGoBack == true)
                    {
                        // Vérifier si la page précédente est une InspectionPage
                        if (NavigationService.GetNavigationService(this).Content is InspectionPage inspectionPage)
                        {
                            // Appeler la méthode pour ajouter le dessin à la page d'inspection
                            inspectionPage.AddDrawingFromPath(filePath);
                            MessageBox.Show("Dessin sauvegardé avec succès!", "Succès", 
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        
                        NavigationService.GoBack();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la création de l'image: {ex.Message}", 
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
} 