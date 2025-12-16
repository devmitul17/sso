"use client";

import { useEffect, useRef, useState } from "react";
import { useSearchParams } from "react-router-dom";
import type { AppInput } from "../schemas/appsSchema";
import type { UserApp } from "@/types/user-app";
import axiosInstance from "@/lib/axios";
import { API_ENDPOINTS } from "@/lib/api";
import { useStore } from "@/store/appStore";
import { useToast } from "@/context/ToastContext";
import { useApiError } from "@/hooks/useApiError";

import Table, { type Action, type Column } from "@/components/common/Table";
import AppDialog from "@/components/common/Dialog";
import DeleteConfirmation from "@/components/common/DeleteConfirmation";
import DeleteConfirmationIcon from "@/components/common/DeleteConfirmationIcon";
import { Button } from "@/components/common/Button";
import EditIcon from "@/components/icons/EditIcon";
import DeleteIcon from "@/components/icons/DeleteIcon";
import AppsForm, { type AppsFormRef } from "@/components/forms/AppsForm";

type DialogMode = "add" | "edit" | "delete";

interface DialogConfig {
  mode: DialogMode;
  app?: Partial<AppInput> | null;
  appId?: number | null;
}

const columns: Column<UserApp>[] = [
  { key: "name", label: "App" },
  { key: "description", label: "Description" },
  { key: "actions", label: "", cellClassName: "max-w-[100px] !text-center" },
];

const Apps: React.FC = () => {
  const formRef = useRef<AppsFormRef>(null);
  const token = useStore((state) => state.token);
  const { showToast } = useToast();
  const { handleError } = useApiError();
  const { setApps: setStoreApps } = useStore();
  const [apps, setApps] = useState<UserApp[]>([]);
  const [searchParams, setSearchParams] = useSearchParams();
  const [totalPages, setTotalPages] = useState(1);
  const [currentPage, setCurrentPage] = useState(
    Number(searchParams.get("page")) || 1
  );
  const [rowsPerPage, setRowsPerPage] = useState(
    Number(searchParams.get("rows")) || 10
  );
  const [search, setSearch] = useState(searchParams.get("search") || "");
  const [statusFilter, setStatusFilter] = useState<"Active" | "InActive">(
    (searchParams.get("status") as "Active" | "InActive") || "Active"
  );

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isFetchingData, setIsFetchingData] = useState(false);

  const [dialog, setDialog] = useState<DialogConfig | null>(null);

  const openDialog = (
    mode: DialogMode,
    app?: Partial<AppInput> | null,
    appId?: number | null
  ) => {
    setDialog({ mode, app, appId });
  };

  const closeDialog = () => setDialog(null);

  const renderDialogContent = () => {
    if (!dialog) return null;

    switch (dialog.mode) {
      case "add":
        return (
          <AppsForm
            ref={formRef}
            mode="add"
            defaultValues={dialog.app || undefined}
            onSubmit={handleSave}
          />
        );
      case "edit":
        return (
          <AppsForm
            ref={formRef}
            mode="edit"
            defaultValues={dialog.app || undefined}
            onSubmit={handleSave}
          />
        );
      case "delete":
        return (
          <DeleteConfirmation message="Are you sure you want to delete this app?" />
        );
      default:
        return null;
    }
  };

  const renderDialogFooter = () => {
    if (!dialog) return null;

    if (dialog.mode === "delete") {
      return (
        <div className="!flex !items-center !justify-center !gap-4">
          <Button
            type="button"
            onClick={closeDialog}
            className="dark-btn uppercase w-[150px] h-[45px]"
          >
            Cancel
          </Button>
          <Button
            type="button"
            onClick={async () => {
              if (dialog.appId) {
                await deleteApp(dialog.appId);
                closeDialog();
              }
            }}
            className="px-4 py-1.5 w-24 rounded-medium !bg-red-600 !text-white hover:!bg-red-700 !transition-colors before:bg-red-900"
            loading={isSubmitting}
          >
            Delete
          </Button>
        </div>
      );
    }

    return (
      <div className="flex justify-center gap-5">
        <Button
          type="button"
          className="dark-btn uppercase w-[150px] h-[45px]"
          onClick={closeDialog}
        >
          Cancel
        </Button>
        <Button
          type="button"
          className="primary-btn uppercase w-[150px] h-[45px]"
          onClick={() => formRef.current?.submit()}
          loading={isSubmitting}
        >
          Save
        </Button>
      </div>
    );
  };

  useEffect(() => {
    const params: Record<string, string> = {};
    if (currentPage > 1) params.page = String(currentPage);
    if (rowsPerPage !== 10) params.rows = String(rowsPerPage);
    if (search) params.search = search;
    if (statusFilter) params.status = statusFilter;

    setSearchParams(params);
  }, [currentPage, rowsPerPage, search, statusFilter, setSearchParams]);

  const actions: Action<UserApp>[] = [
    {
      type: "edit",
      icon: <EditIcon />,
      label: "Edit App",
      handler: async (row) => {
        try {
          const appData = apps.find((x) => x.id === row.id);
          if (appData) {
            const editApp: Partial<AppInput> = {
              name: appData.name,
              description: appData.description,
              recordStatus: appData.recordStatus === "Active",
            };
            openDialog("edit", editApp, appData.id);
          }
        } catch (err) {
          handleError(err);
        }
      },
    },
    {
      type: "delete",
      icon: <DeleteIcon />,
      label: "Delete App",
      handler: (row) => {
        openDialog("delete", null, row.id);
      },
      visible: (_app, filter) => filter === "Active",
    },
  ];

  const handleSave = async (data: AppInput) => {
    const isEditMode = dialog?.mode === "edit";
    const payload = {
      name: data.name,
      description: data.description,
      recordStatus: data.recordStatus ? "Active" : "InActive",
      ...(isEditMode && { id: dialog?.appId }),
    };

    try {
      setIsSubmitting(true);
      await axiosInstance.post(API_ENDPOINTS.USER_APP.ADD_OR_UPDATE, payload);
      setIsSubmitting(false);
      await getApps();
      closeDialog();
      showToast(
        `App ${isEditMode ? "updated" : "added"} successfully.`,
        "success"
      );
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const deleteApp = async (id: number) => {
    try {
      setIsSubmitting(true);
      await axiosInstance.delete(`${API_ENDPOINTS.USER_APP.DELETE(id)}`);
      setIsSubmitting(false);
      await getApps();
      showToast("App deleted successfully.", "success");
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const getApps = async () => {
    try {
      const payload = {
        searchString: search,
        status: statusFilter || "Active",
        pagination: {
          pageNumber: currentPage,
          pageSize: rowsPerPage,
        },
      };

      setIsFetchingData(true);
      const response = await axiosInstance.post(
        `${API_ENDPOINTS.USER_APP.LIST}`,
        payload,
        {
          headers: { Authorization: `Bearer ${token?.token}` },
        }
      );
      setApps(response.data.data || []);
      setStoreApps(response.data.data || []);
      setTotalPages(response.data.totalPages);
      setIsFetchingData(false);
    } catch (err) {
      setIsFetchingData(false);
      handleError(err);
    }
  };

  useEffect(() => {
    if (!token?.token) return;
    if (search.length === 0 || search.length > 2) {
      getApps();
    }
  }, [token, currentPage, rowsPerPage, search, statusFilter]);

  return (
    <div className="content-wrapper">
      <Table<UserApp>
        columns={columns}
        data={apps}
        actions={actions}
        addButtonLabel="Add App"
        searchValue={search}
        loading={isFetchingData}
        onAdd={() => openDialog("add")}
        onSearch={(val) => {
          setSearch(val);
          setCurrentPage(1);
        }}
        onFilterChange={(filter) => {
          setStatusFilter(filter);
          setCurrentPage(1);
        }}
        defaultFilter={statusFilter}
        pagination={{
          currentPage,
          rowsPerPage,
          totalPages,
          onPageChange: setCurrentPage,
          onRowsPerPageChange: (rows) => {
            setRowsPerPage(rows);
            setCurrentPage(1);
          },
        }}
      />

      {/* Unified Dialog */}
      <AppDialog
        open={!!dialog}
        onOpenChange={(open) => {
          if (!open) closeDialog();
        }}
        title={
          dialog?.mode === "add"
            ? "Add App"
            : dialog?.mode === "edit"
            ? "Edit App"
            : dialog?.mode === "delete"
            ? "Delete App"
            : ""
        }
        icon={
          dialog?.mode === "delete" ? <DeleteConfirmationIcon /> : undefined
        }
        bodyClass={
          dialog?.mode === "add" || dialog?.mode === "edit"
            ? "!px-10"
            : "!px-10 !mt-7"
        }
        headerClassName={
          dialog?.mode === "delete"
            ? "px-10 pt-8 text-center"
            : "!px-10 !pt-10 !pb-0"
        }
        footerClassName={
          dialog?.mode === "delete"
            ? "!px-10 !pb-8 !pt-5"
            : "!px-10 !pt-8 !pb-10"
        }
        dialogClassName={
          dialog?.mode === "delete"
            ? "!max-w-md !w-full"
            : "max-w-[650px] w-full"
        }
        footer={renderDialogFooter()}
      >
        {renderDialogContent()}
      </AppDialog>
    </div>
  );
};

export default Apps;
