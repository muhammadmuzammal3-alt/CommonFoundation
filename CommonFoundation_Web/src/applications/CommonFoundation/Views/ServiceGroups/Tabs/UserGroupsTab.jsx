import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { allSharedComponents } from "../../../../../shared";
import { serviceGroupsActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const UserGroupTab = (props) => {
  const { t } = useTranslation("common");

  const gridConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const tableHeaders = [
    {
      Header: "user_groups_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "user_groups_description",
      accessor: "description",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_addUserGroups",
    btnDelete: "btn_deleteUserGroups",
    grid: "grid_userGroup",
  };

  return (
    <>
      <Container>
        <Row>
          <Col>
            <div className="tab__height tabs__table">
              <MultiSelectTabComponent
                tableHeaders={[...tableHeaders]}
                gridConfiguration={gridConfiguration}
                multiSelectGridConfiguration={multiSelectGridConfiguration}
                headerTitle="user_groups"
                elementPrivilegesKeys={elementPrivilegesKeys}
                toastMessage="please_select_user_group"
                gridData={props.userGroups}
                gridAllData={props.allUserGroups}
                setGridData={props.setAssociatedUserGroups}
                isDisabled={props.model.disabled}
              />
            </div>
            <hr />
            <div className="tabs_spinner">
              <Button
                type="button"
                color="success"
                className="icon btn btn-prev btn-success btn-sm pull-left"
                onClick={props.previousTab}
                disabled={props.model.disabled}
              >
                <p>
                  <ChevronLeftIcon /> {t("previous")}
                </p>
              </Button>
              <Button
                type="button"
                color="success"
                className="icon icon--right btn btn-next btn-success btn-sm pull-right"
                onClick={props.nextTab}
                disabled={props.model.disabled}
              >
                <p>
                  {t("next")} <ChevronRightIcon />
                </p>
              </Button>
            </div>
          </Col>
        </Row>
      </Container>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allUserGroups: state.userGroup.allUserGroups,
  userGroups: state.serviceGroups.userGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedUserGroups: (data) =>
    dispatch(serviceGroupsActions.setAssociatedUserGroups(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(UserGroupTab);
