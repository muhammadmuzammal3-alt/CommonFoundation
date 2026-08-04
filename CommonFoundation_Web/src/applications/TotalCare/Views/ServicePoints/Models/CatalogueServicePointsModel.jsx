import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import { servicePointsActions } from "../../../Redux/Actions";
import { servicePointsConstants } from "../../../Constants";
import { allSharedComponents } from "../../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../../system";

//You can extract any shared component needed from here.
const { Protect, ReactTableWithoutPagination } = allSharedComponents;

const { COMPONENT_NAME } = servicePointsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const CatalogueServicePointsModel = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const handleSubmit = () => {
    let selectedRowsIds = [];
    props.selectedRows.forEach((row) => {
      selectedRowsIds = [...selectedRowsIds, row.id];
    });
    // check null case to submit form
    if (
      props.selectedCatalogue === null &&
      props.selectedDowntimeCategory === null
    ) {
      return;
    }
    let dataToSend = {
      messageCatalogeId: props.selectedCatalogue
        ? props.selectedCatalogue.id
        : null,
      servicePointsIds: selectedRowsIds,
      downtimeMessageCategoryId: props.selectedDowntimeCategory
        ? props.selectedDowntimeCategory.id
        : null,
      applyChanges: true,
    };

    props.multipleUpdateItem(dataToSend, props.gridState);
    props.isCatalogueAssociated(false);
  };

  const TableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };

  const ServicePointsHeaders = [
    {
      Header: t("name"),
      accessor: "name",
    },
    {
      Header: t("code"),
      accessor: "code",
    },
    {
      id: "ipAddress",
      Header: "ip_address",
      accessor: "ipAddress",
    },
    {
      id: "computerName",
      Header: "computer_name",
      accessor: "computerName",
    },
  ];

  return (
    <Container>
      <Row>
        <Col>
          <div className="form-height-without-tabs scrollable">
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.TABLE}
              itemName="grid_servicePoints"
            >
              <ReactTableWithoutPagination
                columns={[...ServicePointsHeaders]}
                data={props.associatedCatalogueServicePoints}
                tableConfiguration={TableConfiguration}
                itemName="btn_deleteServicePoints"
              />
            </Protect>
          </div>
          <hr />
          {spinner(CREATE + UPDATE) > -1 ? (
            <div className="text-center">
              <div className="spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="btn_submit"
            >
              <Button
                type="button"
                color="success"
                className="submit-button"
                onClick={handleSubmit}
              >
                {t("confirm_changes")}
              </Button>
            </Protect>
          )}
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => {
  return {
    spinnerActions: state.system.spinnerActions,
    selectedRows: state.system.selectedRows,
    associatedCatalogueServicePoints:
      state.totalCareServicePoints.associatedCatalogueServicePoints,
    selectedCatalogue: state.totalCareServicePoints.selectedCatalogue,
    selectedDowntimeCategory:
      state.totalCareServicePoints.selectedDowntimeCategory,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    multipleUpdateItem: (data, gridState) =>
      dispatch(servicePointsActions.multipleUpdateItem(data, gridState)),
    isCatalogueAssociated: (flag) =>
      dispatch(servicePointsActions.isCatalogueAssociated(flag)),
  };
};

//mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(CatalogueServicePointsModel);
