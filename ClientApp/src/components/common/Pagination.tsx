import React from "react";

interface PaginationProps {
  currentPage: number;
  totalPages: number;
  rowsPerPage: number;
  onPageChange: (page: number) => void;
  onRowsPerPageChange: (rows: number) => void;
  rowsOptions?: number[]; // optional, default options if not provided
}

const Pagination: React.FC<PaginationProps> = ({
  currentPage,
  totalPages,
  rowsPerPage,
  onPageChange,
  onRowsPerPageChange,
  rowsOptions = [5, 10, 20, 50],
}) => {
  const getPageNumbers = () => {
    return [currentPage];
  };

  const handlePrevious = () => {
    if (currentPage > 1) onPageChange(currentPage - 1);
  };

  const handleNext = () => {
    if (currentPage < totalPages) onPageChange(currentPage + 1);
  };

  return (
    <div className="flex items-center justify-between gap-4">
      {/* Rows per page */}
      <div className="flex items-center space-x-2">
        <span className="text-gray-700">Rows per page:</span>
        <select
          value={rowsPerPage}
          onChange={(e) => onRowsPerPageChange(Number(e.target.value))}
          className="border border-gray-300 rounded px-2 py-1"
        >
          {rowsOptions.map((option) => (
            <option key={option} value={option}>
              {option}
            </option>
          ))}
        </select>
      </div>

      {/* Pagination buttons */}
      <div className="flex items-center space-x-0.5">
        <button
          onClick={handlePrevious}
          disabled={currentPage === 1}
          className="h-9 w-9 rounded-medium flex items-center justify-center disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-200"
        >
          <svg
            width="8"
            height="14"
            viewBox="0 0 8 14"
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
          >
            <path
              d="M7.00055 14C6.74055 14 6.49055 13.9 6.29055 13.71L0.290547 7.71001C-0.0994531 7.32001 -0.0994531 6.69001 0.290547 6.30001L6.29055 0.300007C6.68055 -0.0899927 7.31055 -0.0899927 7.70055 0.300007C8.09055 0.690007 8.09055 1.32001 7.70055 1.71001L2.41055 7.00001L7.70055 12.29C8.09055 12.68 8.09055 13.31 7.70055 13.7C7.50055 13.9 7.25055 13.99 6.99055 13.99L7.00055 14Z"
              fill="#979797"
            />
          </svg>
        </button>

        {getPageNumbers().map((page) => (
          <button
            key={page}
            onClick={() => onPageChange(page)}
            className={`h-9 w-9 rounded-medium flex items-center justify-center hover:bg-gray-200 ${
              page === currentPage
                ? "bg-primary-800 text-white hover:bg-primary-500"
                : "bg-white text-gray-700"
            }`}
          >
            {page}
          </button>
        ))}

        <button
          onClick={handleNext}
          disabled={(currentPage === totalPages) || (totalPages === 0)}
          className="h-9 w-9 rounded-medium flex items-center justify-center disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-200"
        >
          <svg
            width="8"
            height="14"
            viewBox="0 0 8 14"
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
          >
            <path
              d="M0.999453 14.0001C1.25945 14.0001 1.50945 13.9001 1.70945 13.7101L7.70945 7.71007C8.09945 7.32007 8.09945 6.69007 7.70945 6.30007L1.70945 0.300068C1.31945 -0.0899316 0.689453 -0.0899316 0.299453 0.300068C-0.0905466 0.690068 -0.0905466 1.32007 0.299453 1.71007L5.58945 7.00007L0.299453 12.2901C-0.0905466 12.6801 -0.0905466 13.3101 0.299453 13.7001C0.499453 13.9001 0.749454 13.9901 1.00945 13.9901L0.999453 14.0001Z"
              fill="#979797"
            />
          </svg>
        </button>
      </div>
    </div>
  );
};

export default Pagination;
