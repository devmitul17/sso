"use client";

import React, { useState } from "react";
import {
  Table as ShadTable,
  TableHeader,
  TableRow,
  TableHead,
  TableBody,
  TableCell,
} from "@/components/ui/table";
import {
  Tooltip,
  TooltipTrigger,
  TooltipContent,
  TooltipProvider,
} from "@/components/ui/tooltip";

import Pagination from "./Pagination";
import { CustomSelect } from "./Select";
import { Spinner } from "./Spinner";

export interface SelectOption {
  label: string;
  value: string | number;
}

export interface Column<T> {
  key: keyof T | "actions";
  label: string;
  render?: (row: T) => React.ReactNode;
  cellClassName?: string;
}

export interface Action<T> {
  type: string;
  label: string;
  icon: React.ReactNode;
  loader?: React.ReactNode;
  handler: (row: T) => void;
  visible?: (row: T, filter: "Active" | "InActive") => boolean;
}

// Union type: either normal button OR custom render button

export type HeaderButton =
  | {
      label: string;
      icon?: React.ReactNode;
      onClick: () => void;
      className?: string;
      render?: never;
    }
  | {
      render: () => React.ReactNode;
      label?: never;
      icon?: never;
      onClick?: never;
      className?: never;
    };

export interface TableProps<T> {
  columns: Column<T>[];
  data: T[];
  actions?: Action<T>[];
  searchValue?: string;
  defaultFilter?: "Active" | "InActive";
  addButtonLabel?: string;
  headerButtons?: HeaderButton[];
  loading?: boolean;
  skeletonRowCount?: number;
  pagination?: {
    currentPage: number;
    rowsPerPage: number;
    totalPages: number;
    rowsOptions?: number[];
    onPageChange: (page: number) => void;
    onRowsPerPageChange: (rows: number) => void;
  };
  onSearch?: (value: string) => void;
  onAdd?: () => void;
  onFilterChange?: (filter: "Active" | "InActive") => void;

  showSelect?: boolean;
  selectLabel?: string;
  selectOptions?: SelectOption[];
  selectedValue?: string | number;
  onSelectChange?: (value: string | number) => void;
}

const Table = <T extends object>({
  columns,
  data,
  actions = [],
  searchValue,
  defaultFilter,
  addButtonLabel,
  loading = false,
  skeletonRowCount = 5,
  pagination,
  showSelect,
  selectLabel,
  selectOptions,
  selectedValue,
  headerButtons,
  onSelectChange,
  onAdd,
  onSearch,
  onFilterChange,
}: TableProps<T>) => {
  const [activeFilter, setActiveFilter] = useState<"Active" | "InActive">(
    defaultFilter ?? "Active"
  );

  const [loadingActions, setLoadingActions] = useState<Record<string, boolean>>(
    {}
  );

  const handleActionClick = async (
    row: T,
    act: Action<T>,
    rowIndex: number
  ) => {
    const key = `${rowIndex}-${act.type}`;
    setLoadingActions((prev) => ({ ...prev, [key]: true }));

    try {
      await act.handler(row);
    } finally {
      setLoadingActions((prev) => ({ ...prev, [key]: false }));
    }
  };

  return (
    <div className="common-card px-[30px] py-[30px]">
      {/* Toolbar */}
      <div className="flex items-center justify-between mb-[20px] flex-wrap gap-2">
        {/* Search & Filter */}
        <div className="flex items-center gap-2">
          {onSearch && (
            <div className="search-input relative flex items-center">
              {/* Left search icon */}
              <div className="absolute left-2 pointer-events-none">
                <svg
                  width="19"
                  height="19"
                  viewBox="0 0 19 19"
                  fill="none"
                  xmlns="http://www.w3.org/2000/svg"
                >
                  <path
                    d="M7.77944 15.5573C3.48943 15.5573 0 12.0676 0 7.78001C0 3.49244 3.48943 0 7.77944 0C12.0695 0 15.5589 3.48968 15.5589 7.78001C15.5589 12.0703 12.0695 15.56 7.77944 15.56V15.5573ZM7.77944 1.38041C4.25136 1.38041 1.38031 4.25167 1.38031 7.78001C1.38031 11.3083 4.25136 14.1796 7.77944 14.1796C11.3075 14.1796 14.1786 11.3083 14.1786 7.78001C14.1786 4.25167 11.3075 1.38041 7.77944 1.38041Z"
                    fill="#979797"
                  />
                  <path
                    d="M18.3085 19C18.1318 19 17.9551 18.9337 17.8198 18.7985L12.3013 13.2796C12.0308 13.009 12.0308 12.5728 12.3013 12.3022C12.5719 12.0317 13.0081 12.0317 13.2786 12.3022L18.7971 17.8211C19.0676 18.0917 19.0676 18.5279 18.7971 18.7985C18.6618 18.9337 18.4851 19 18.3085 19Z"
                    fill="#979797"
                  />
                </svg>
              </div>

              {/* Input */}

              <input
                placeholder="Search User"
                className="pl-8 !pr-8 border rounded-md h-10"
                value={searchValue ?? ""}
                onChange={(e) => onSearch?.(e.target.value)}
              />

              {searchValue && searchValue?.length > 2 && (
                <button
                  type="button"
                  onClick={() => onSearch?.("")}
                  className="absolute right-2 text-gray-500 hover:text-gray-800"
                >
                  <svg
                    xmlns="http://www.w3.org/2000/svg"
                    className="h-4 w-4"
                    fill="none"
                    viewBox="0 0 24 24"
                    stroke="currentColor"
                    strokeWidth="2"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      d="M6 18L18 6M6 6l12 12"
                    />
                  </svg>
                </button>
              )}
            </div>
          )}

          {onFilterChange && (
            <div className="bg-[#CDCDCD] rounded-medium ml-4 flex">
              <button
                onClick={() => {
                  setActiveFilter("InActive");
                  onFilterChange("InActive");
                }}
                className={`rounded-medium text-[15px] text-white font-medium transition-all min-w-[80px] min-h-[45px] 
          ${
            activeFilter === "InActive"
              ? "bg-primary-800 shadow-[-3px_0px_6px_0px_rgba(0,0,0,0.25)]"
              : ""
          }`}
              >
                InActive
              </button>
              <button
                onClick={() => {
                  setActiveFilter("Active");
                  onFilterChange("Active");
                }}
                className={`rounded-medium text-[15px] text-white font-medium transition-all min-w-[80px] min-h-[45px] 
          ${
            activeFilter === "Active"
              ? "bg-primary-800 shadow-[-3px_0px_6px_0px_rgba(0,0,0,0.25)]"
              : ""
          }`}
              >
                Active
              </button>
            </div>
          )}

          {showSelect && selectOptions && (
            <div className="flex items-center gap-2 ml-4">
              {selectLabel && (
                <label className="text-sm font-medium text-gray-600">
                  {selectLabel}
                </label>
              )}
              <CustomSelect
                className="w-[150px]"
                options={selectOptions}
                value={selectedValue}
                onChange={(val) => onSelectChange?.(val)}
                placeholder="Select an option"
              />
            </div>
          )}
        </div>

        <div className="flex items-center gap-2">
          {headerButtons?.map((btn, idx) =>
            btn.render ? (
              <React.Fragment key={idx}>{btn.render()}</React.Fragment>
            ) : (
              <button
                key={idx}
                onClick={btn.onClick}
                className={`flex items-center justify-center gap-2 primary-btn h-[45px] min-w-[160px] ${
                  btn.className ?? ""
                }`}
              >
                {btn.icon}
                {btn.label}
              </button>
            )
          )}

          {addButtonLabel && (
            <button
              onClick={onAdd}
              className="flex items-center justify-center gap-2 primary-btn h-[45px] min-w-[160px]"
            >
              <span className="flex items-center justify-center gap-2 relative z-[2]">
                <svg
                  width="12"
                  height="12"
                  viewBox="0 0 12 12"
                  fill="none"
                  xmlns="http://www.w3.org/2000/svg"
                >
                  <path
                    d="M10.8 4.8H7.2V1.2C7.2 0.54 6.66 0 6 0C5.34 0 4.8 0.54 4.8 1.2V4.8H1.2C0.54 4.8 0 5.34 0 6C0 6.66 0.54 7.2 1.2 7.2H4.8V10.8C4.8 11.46 5.34 12 6 12C6.66 12 7.2 11.46 7.2 10.8V7.2H10.8C11.46 7.2 12 6.66 12 6C12 5.34 11.46 4.8 10.8 4.8Z"
                    fill="white"
                  />
                </svg>
                {addButtonLabel}
              </span>
            </button>
          )}
        </div>
      </div>

      {/* Table */}
      <div className="table-responsive sso-table">
        <ShadTable>
          <TableHeader>
            <TableRow>
              {columns.map((col) => (
                <TableHead key={col.label} className={col.cellClassName}>
                  {col.label}
                </TableHead>
              ))}
            </TableRow>
          </TableHeader>

          <TableBody>
            {loading ? (
              Array.from({ length: skeletonRowCount }).map((_, rowIndex) => (
                <TableRow key={`skeleton-${rowIndex}`}>
                  {columns.map((col, colIndex) => (
                    <TableCell
                      key={`skeleton-cell-${rowIndex}-${colIndex}`}
                      className={col.cellClassName}
                    >
                      <div className="h-4 bg-gray-300 rounded animate-pulse w-full max-w-[200px]" />
                    </TableCell>
                  ))}
                </TableRow>
              ))
            ) : data.length > 0 ? (
              data.map((row, i) => (
                <TableRow key={i}>
                  {columns.map((col) => (
                    <TableCell key={col.label} className={col.cellClassName}>
                      {col.key !== "actions" ? (
                        col.render ? (
                          col.render(row)
                        ) : (
                          String(row[col.key as keyof T] ?? "")
                        )
                      ) : (
                        <div className="flex gap-2">
                          {actions
                            .filter(
                              (act) => act.visible?.(row, activeFilter) ?? true
                            )
                            .map((act) => {
                              const key = `${i}-${act.type}`;
                              const isLoading = loadingActions[key];

                              return (
                                <TooltipProvider key={act.type}>
                                  <Tooltip>
                                    <TooltipTrigger asChild>
                                      <button
                                        onClick={() =>
                                          handleActionClick(row, act, i)
                                        }
                                        className="rounded-medium hover:bg-primary-200 h-8 w-8 flex items-center justify-center group/button"
                                      >
                                        {isLoading
                                          ? act.loader ?? <Spinner />
                                          : act.icon}
                                      </button>
                                    </TooltipTrigger>
                                    <TooltipContent>
                                      <p>{act.label}</p>
                                    </TooltipContent>
                                  </Tooltip>
                                </TooltipProvider>
                              );
                            })}
                        </div>
                      )}
                    </TableCell>
                  ))}
                </TableRow>
              ))
            ) : (
              <TableRow>
                <TableCell
                  colSpan={columns.length}
                  className="text-center text-gray-500 py-4"
                >
                  No data available
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </ShadTable>
      </div>

      {/* Pagination (Optional) */}
      {pagination && (
        <div className="mt-[30px]">
          <Pagination
            currentPage={pagination.currentPage}
            totalPages={pagination.totalPages}
            rowsPerPage={pagination.rowsPerPage}
            onPageChange={pagination.onPageChange}
            onRowsPerPageChange={pagination.onRowsPerPageChange}
            rowsOptions={pagination.rowsOptions ?? [5, 10, 20, 50]}
          />
        </div>
      )}
    </div>
  );
};

export default Table;
