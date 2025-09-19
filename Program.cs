//*****************************************************************************
//** 3484. Design Spreadsheet                                       leetcode **
//*****************************************************************************
//** A grid of letters, rows in line,                                        **
//** Each cell holds numbers, neat, confined.                                **
//** With formulas parsed, the sums appear,                                  **
//** Fast as thought, the answers clear.                                     **
//*****************************************************************************

typedef struct
{
    int rows;
    int **cells;
} Spreadsheet;

Spreadsheet* spreadsheetCreate(int rows)
{
    Spreadsheet* obj = (Spreadsheet*)malloc(sizeof(Spreadsheet));
    obj->rows = rows;
    obj->cells = (int**)malloc(rows * sizeof(int*));
    for (int i = 0; i < rows; i++)
    {
        obj->cells[i] = (int*)calloc(26, sizeof(int));
    }
    return obj;
}

void spreadsheetSetCell(Spreadsheet* obj, char* cell, int value)
{
    int col = cell[0] - 'A';
    int row = atoi(cell + 1) - 1;
    if (row >= 0 && row < obj->rows && col >= 0 && col < 26)
    {
        obj->cells[row][col] = value;
    }
}

void spreadsheetResetCell(Spreadsheet* obj, char* cell)
{
    int col = cell[0] - 'A';
    int row = atoi(cell + 1) - 1;
    if (row >= 0 && row < obj->rows && col >= 0 && col < 26)
    {
        obj->cells[row][col] = 0;
    }
}

int spreadsheetGetValue(Spreadsheet* obj, char* formula)
{
    int ans = 0;
    char* expr = formula + 1;
    char* token = strtok(expr, "+");

    while (token != NULL)
    {
        if (isdigit(token[0]))
        {
            ans += atoi(token);
        }
        else
        {
            int col = token[0] - 'A';
            int row = atoi(token + 1) - 1;
            if (row >= 0 && row < obj->rows && col >= 0 && col < 26)
            {
                ans += obj->cells[row][col];
            }
        }
        token = strtok(NULL, "+");
    }
    return ans;
}

void spreadsheetFree(Spreadsheet* obj)
{
    for (int i = 0; i < obj->rows; i++)
    {
        free(obj->cells[i]);
    }
    free(obj->cells);
    free(obj);
}

/**
 * Your Spreadsheet struct will be instantiated and called as such:
 * Spreadsheet* obj = spreadsheetCreate(rows);
 * spreadsheetSetCell(obj, cell, value);
 
 * spreadsheetResetCell(obj, cell);
 
 * int param_3 = spreadsheetGetValue(obj, formula);
 
 * spreadsheetFree(obj);
*/