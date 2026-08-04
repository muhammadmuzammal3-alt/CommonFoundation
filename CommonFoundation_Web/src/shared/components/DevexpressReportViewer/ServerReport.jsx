import React, { useEffect, useRef, useState } from "react";
import ko from "knockout";
import { connect } from "react-redux";
import "devexpress-reporting/dx-webdocumentviewer";
import { updateReportTitle } from "../../../redux/actions";
import {
  PreviewElements,
  ActionId,
} from "devexpress-reporting/dx-webdocumentviewer";
import "../../../../node_modules/jquery-ui/themes/base/all.css";
import "../../../../node_modules/devextreme/dist/css/dx.light.css";
import "../../../../node_modules/@devexpress/analytics-core/dist/css/dx-analytics.common.css";
import "../../../../node_modules/@devexpress/analytics-core/dist/css/dx-analytics.light.css";
import "../../../../node_modules/devexpress-reporting/dist/css/dx-webdocumentviewer.css";
import { ajaxSetup } from "@devexpress/analytics-core/analytics-utils";
import { Col, Container, Row } from "reactstrap";
import { getItemFromStorage } from "../../../system";

const ServerReport = (props) => {
  const { reportDetail } = props;

  const ReportViewerRef = useRef();
  const [reportName, setReportName] = useState("");
  const [reportTitle, setReportTitle] = useState("");

  let lng = getItemFromStorage("locale");

  const reportUrl = ko.observable(`${reportName}|${lng}`);
  const requestOptions = {
    host: "http://unixforapi.hazelsoft.net/api/v1/reports/",
    invokeAction: "DXXRDV", // Use this line for the ASP.NET Core backend.
  };

  const callbacks = {
    // Report open without waiting for parameters value
    ParametersInitialized: function (s, e) {
      e.Submit();
    },
    // hide right-panel search options
    CustomizeElements: function (s, e) {
      var panelPart = e.GetById(PreviewElements.RightPanel);
      panelPart.model.searchModel.dispose();
    },
    // hide toolbar commands
    CustomizeMenuActions: function (s, e) {
      let search = e.GetById(ActionId.Search);
      if (search) search.visible = false;
      let print = e.GetById(ActionId.Print);
      if (print) print.visible = false;
      let printPage = e.GetById(ActionId.PrintPage);
      if (printPage) printPage.visible = false;
      let Highlight = e.GetById(ActionId.HighlightEditingFields);
      if (Highlight) Highlight.visible = false;
    },
    // hide right-panel export options
    CustomizeExportOptions: function (s, e) {
      e.HideExportOptionsPanel();
    },
    OnExport: function (s, e) {
      e.FormData["Authorization"] = `Bearer ${props.jwt}`;
    },
  };

  useEffect(() => {
    const currentRef = ReportViewerRef.current;
    ajaxSetup.ajaxSettings = {
      headers: { Authorization: `Bearer ${props.jwt}` },
    };
    if (reportName !== "") {
      ko.applyBindings(
        {
          reportUrl: reportUrl, // The URL of a report to open in the Document Viewer when the application starts.
          requestOptions: requestOptions,
          callbacks: callbacks,
        },
        ReportViewerRef.current
      );

      // Anything in here is fired on component unmount.
      return () => {
        ko.cleanNode(currentRef);
      };
    }
    // eslint-disable-next-line
  }, [reportName]);

  useEffect(() => {
    if (reportDetail) {
      setReportName(reportDetail.reportName);
      setReportTitle(reportDetail.reportTitle);
      props.updateReportTitle(null);
    }
    // eslint-disable-next-line
  }, [reportDetail]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="page-title pt-2 mb-3">
            <h3 className="page-title">{reportTitle}</h3>
          </div>
        </Col>
      </Row>
      <div style={{ width: "100%", height: "1000px" }}>
        <div ref={ReportViewerRef} data-bind="dxReportViewer: $data"></div>
      </div>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  reportDetail: state.sidebar.reportDetail,
  jwt: state.authentication.jwt,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  updateReportTitle: (data) => dispatch(updateReportTitle(data)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(ServerReport);
