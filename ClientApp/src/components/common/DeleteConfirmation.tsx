"use client";

import React from "react";

type DeleteConfirmationProps = {
  message?: string;
};

const DeleteConfirmation: React.FC<DeleteConfirmationProps> = ({
  message = "Are you sure you want to delete this user?",
}) => {
  return (
    <div className="text-center">
      <p className="text-sm text-gray-600  text-center">{message}</p>
    </div>
  );
};

export default DeleteConfirmation;
