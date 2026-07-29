using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Game2048.ViewModels
{
    public partial class GameViewModel : ObservableObject
    {
        private const int Size = 4;
        private readonly Random _random = new();
        private int[,] _field;
        private bool _canMove;

        [ObservableProperty]
        private int _score;

        [ObservableProperty]
        private int _highScore;

        public ObservableCollection<Tile> Tiles { get; } = new();

        public bool CanMove
        {
            get => _canMove;
            set => SetProperty(ref _canMove, value);
        }

        public GameViewModel()
        {
            _field = new int[Size, Size];
            Debug.WriteLine("=== ИГРА ЗАПУЩЕНА ===");
            ResetGame();
        }

        [RelayCommand]
        private void Move(string direction)
        {
            Debug.WriteLine($"Move: {direction}");
            bool moved = false;
            switch (direction)
            {
                case "Up":
                    for (int col = 0; col < Size; col++)
                        if (MoveColumnUp(col)) moved = true;
                    break;
                case "Down":
                    for (int col = 0; col < Size; col++)
                        if (MoveColumnDown(col)) moved = true;
                    break;
                case "Left":
                    for (int row = 0; row < Size; row++)
                        if (MoveRowLeft(row)) moved = true;
                    break;
                case "Right":
                    for (int row = 0; row < Size; row++)
                        if (MoveRowRight(row)) moved = true;
                    break;
            }

            if (moved)
            {
                AddNewNumber();
                UpdateTiles();
                CheckGameOver();
            }
        }

        [RelayCommand]
        private void NewGame()
        {
            Debug.WriteLine("=== НОВАЯ ИГРА ===");
            ResetGame();
        }

        private void ResetGame()
        {
            Debug.WriteLine("ResetGame()");

            // Очищаем поле
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    _field[i, j] = 0;

            // === ТЕСТОВЫЕ ПЛИТКИ (ЧТОБЫ УВИДЕТЬ ЦВЕТА) ===
            _field[0, 0] = 2;
            _field[0, 1] = 4;
            _field[0, 2] = 8;
            _field[0, 3] = 16;
            _field[1, 0] = 32;
            _field[1, 1] = 64;
            _field[1, 2] = 128;
            _field[1, 3] = 256;
            _field[2, 0] = 512;
            _field[2, 1] = 1024;
            _field[2, 2] = 2048;
            _field[2, 3] = 2;
            // ==========================================

            // Очищаем коллекцию плиток
            Tiles.Clear();

            // Добавляем плитки из _field
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    Tiles.Add(new Tile { Value = _field[i, j] });

            // Обновляем счёт
            Score = 0;
            HighScore = 0;
            CanMove = true;

            // Выводим поле в консоль
            PrintField();
        }

        private void AddNewNumber()
        {
            var emptyCells = new System.Collections.Generic.List<(int, int)>();
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    if (_field[i, j] == 0)
                        emptyCells.Add((i, j));

            if (emptyCells.Count == 0) return;

            var (r, c) = emptyCells[_random.Next(emptyCells.Count)];
            _field[r, c] = _random.NextDouble() < 0.9 ? 2 : 4;
            Debug.WriteLine($"Добавлена плитка: {_field[r, c]} в ({r}, {c})");
        }

        private void UpdateTiles()
        {
            Debug.WriteLine("UpdateTiles()");
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                {
                    Tiles[i * Size + j].Value = _field[i, j];
                }

            if (Score > HighScore) HighScore = Score;
            PrintField();
        }

        private void PrintField()
        {
            Debug.WriteLine("=== ПОЛЕ ===");
            for (int i = 0; i < Size; i++)
            {
                string row = "";
                for (int j = 0; j < Size; j++)
                    row += _field[i, j] + "\t";
                Debug.WriteLine(row);
            }
        }

        // ===== ЛОГИКА ДВИЖЕНИЯ =====

        private bool MoveColumnUp(int col)
        {
            bool moved = false;
            for (int r = 1; r < Size; r++)
            {
                if (_field[r, col] == 0) continue;
                int k = r;
                while (k > 0 && _field[k - 1, col] == 0)
                {
                    _field[k - 1, col] = _field[k, col];
                    _field[k, col] = 0;
                    k--;
                    moved = true;
                }
                if (k > 0 && _field[k - 1, col] == _field[k, col])
                {
                    _field[k - 1, col] *= 2;
                    Score += _field[k - 1, col];
                    _field[k, col] = 0;
                    moved = true;
                }
            }
            return moved;
        }

        private bool MoveColumnDown(int col)
        {
            bool moved = false;
            for (int r = Size - 2; r >= 0; r--)
            {
                if (_field[r, col] == 0) continue;
                int k = r;
                while (k < Size - 1 && _field[k + 1, col] == 0)
                {
                    _field[k + 1, col] = _field[k, col];
                    _field[k, col] = 0;
                    k++;
                    moved = true;
                }
                if (k < Size - 1 && _field[k + 1, col] == _field[k, col])
                {
                    _field[k + 1, col] *= 2;
                    Score += _field[k + 1, col];
                    _field[k, col] = 0;
                    moved = true;
                }
            }
            return moved;
        }

        private bool MoveRowLeft(int row)
        {
            bool moved = false;
            for (int c = 1; c < Size; c++)
            {
                if (_field[row, c] == 0) continue;
                int k = c;
                while (k > 0 && _field[row, k - 1] == 0)
                {
                    _field[row, k - 1] = _field[row, k];
                    _field[row, k] = 0;
                    k--;
                    moved = true;
                }
                if (k > 0 && _field[row, k - 1] == _field[row, k])
                {
                    _field[row, k - 1] *= 2;
                    Score += _field[row, k - 1];
                    _field[row, k] = 0;
                    moved = true;
                }
            }
            return moved;
        }

        private bool MoveRowRight(int row)
        {
            bool moved = false;
            for (int c = Size - 2; c >= 0; c--)
            {
                if (_field[row, c] == 0) continue;
                int k = c;
                while (k < Size - 1 && _field[row, k + 1] == 0)
                {
                    _field[row, k + 1] = _field[row, k];
                    _field[row, k] = 0;
                    k++;
                    moved = true;
                }
                if (k < Size - 1 && _field[row, k + 1] == _field[row, k])
                {
                    _field[row, k + 1] *= 2;
                    Score += _field[row, k + 1];
                    _field[row, k] = 0;
                    moved = true;
                }
            }
            return moved;
        }

        private void CheckGameOver()
        {
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    if (_field[i, j] == 0) return;

            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size - 1; j++)
                    if (_field[i, j] == _field[i, j + 1]) return;

            for (int j = 0; j < Size; j++)
                for (int i = 0; i < Size - 1; i++)
                    if (_field[i, j] == _field[i + 1, j]) return;

            CanMove = false;
            Debug.WriteLine("=== ИГРА ОКОНЧЕНА ===");
        }
    }
}