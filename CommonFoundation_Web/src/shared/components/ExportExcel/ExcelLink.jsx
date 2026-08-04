import React from "react";
import {
  ExcelExport,
  ExcelExportColumn,
} from "@progress/kendo-react-excel-export";

const ExcelLink = ({ data, filename, headers, exportRef }) => {
  return (
    <ExcelExport data={data} fileName={filename} ref={exportRef}>
      {headers.map((field, index) => (
        <ExcelExportColumn key={index} field={field.key} title={field.label} />
      ))}
    </ExcelExport>
  );
};
export default ExcelLink;
