import * as XLSX from "xlsx";

export type SpreadsheetType = "xlsx" | "csv";

export interface SpreadsheetOptions {
  type?: SpreadsheetType;
  columnOrder?: string[];
  headers?: string[];
  note?: string;
  noteRowIndex?: number;
}

export const downloadSpreadsheet = (
  data: Array<Record<string, unknown>> | string[][],
  filename: string,
  options?: SpreadsheetOptions
): void => {
  const knownExts = [".csv", ".xlsx"];
  let base = filename;
  for (const ext of knownExts) {
    if (base.toLowerCase().endsWith(ext)) {
      base = base.slice(0, -ext.length);
      break;
    }
  }

  const finalType: SpreadsheetType = options?.type ?? "csv";
  const finalExt = finalType === "xlsx" ? ".xlsx" : ".csv";
  const normalizedFilename = base.replace(/\.+$/, "").trim() + finalExt;

  // --- rows & headers ---
  let rows: string[][] = [];
  let headers: string[] = [];

  if (!Array.isArray(data[0])) {
    const first = data[0] as Record<string, unknown>;
    headers = options?.headers ?? options?.columnOrder ?? Object.keys(first);

    rows = [headers];
    for (const item of data as Record<string, unknown>[]) {
      rows.push(headers.map((h) => String(item[h] ?? "")));
    }
  } else {
    headers = options?.headers ?? (data[0] as string[]);
    const d = data as string[][];
    rows = [headers, ...d.slice(1)];
  }

  // --- add note row at specific position ---
  let noteRowIndex: number | null = null;
  if (options?.note) {
    const noteRow = new Array(headers.length).fill("");
    noteRow[0] = options.note;

    const insertIndex = options.noteRowIndex ?? rows.length;

    // Fill empty rows if insertIndex is beyond current rows
    while (insertIndex > rows.length) {
      rows.push(new Array(headers.length).fill(""));
    }

    rows.splice(insertIndex, 0, noteRow);
    noteRowIndex = insertIndex;
  }

  // --- create worksheet ---
  const worksheet = XLSX.utils.aoa_to_sheet(rows);

  // --- apply merge for note row ---
  if (noteRowIndex !== null) {
    worksheet["!merges"] = worksheet["!merges"] || [];
    worksheet["!merges"].push({
      s: { r: noteRowIndex, c: 0 },
      e: { r: noteRowIndex, c: headers.length - 1 },
    });

    // Apply wrap text style to note cell (for XLSX only)
    const noteCellRef = XLSX.utils.encode_cell({ r: noteRowIndex, c: 0 });
    worksheet[noteCellRef].s = { alignment: { wrapText: true, vertical: "top" } };
  }

  // --- create workbook ---
  const workbook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(workbook, worksheet, "Sheet1");

  // --- write file ---
  XLSX.writeFile(workbook, normalizedFilename, {
    bookType: finalType === "xlsx" ? "xlsx" : "csv",
    type: "binary",
  });
};
